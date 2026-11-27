using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Config;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public sealed class SecureChannelRequestEnricher : ISecureChannelRequestEnricher
{
	private readonly Layer1Options _options;
	private readonly ProviderSessionStore _sessionStore;

	public SecureChannelRequestEnricher(
		IOptions<Layer1Options> options,
		ProviderSessionStore sessionStore)
	{
		_options = options.Value;
		_sessionStore = sessionStore;
	}

	public string ResolveBaseUrl()
	{
		var secureChannel = _sessionStore.Get()?.SecureChannel;
		if (secureChannel == null || string.IsNullOrWhiteSpace(secureChannel.BaseUrl))
		{
			return _options.ApiLayerApp.BaseUrl;
		}

		if (!Uri.TryCreate(secureChannel.BaseUrl, UriKind.Absolute, out var uri))
		{
			return secureChannel.BaseUrl.TrimEnd('/');
		}

		if (!secureChannel.Port.HasValue || secureChannel.Port.Value <= 0 || !uri.IsDefaultPort)
		{
			return secureChannel.BaseUrl.TrimEnd('/');
		}

		var builder = new UriBuilder(uri)
		{
			Port = secureChannel.Port.Value
		};

		return builder.Uri.ToString().TrimEnd('/');
	}

	public HttpMessageHandler BuildHandler()
	{
		var secureChannel = _sessionStore.Get()?.SecureChannel;
		var handler = new HttpClientHandler();

		if (secureChannel == null)
		{
			return handler;
		}

		var tls = (secureChannel.AllowedTlsVersion ?? string.Empty).Trim().ToUpperInvariant();
		handler.SslProtocols = tls switch
		{
			"TLS1.2" or "TLS12" => SslProtocols.Tls12,
			"TLS1.3" or "TLS13" => SslProtocols.Tls13,
			_ => handler.SslProtocols
		};

		if (!string.IsNullOrWhiteSpace(secureChannel.ClientCertificateReference) &&
			File.Exists(secureChannel.ClientCertificateReference))
		{
#pragma warning disable SYSLIB0057
			var cert = string.IsNullOrWhiteSpace(secureChannel.ClientCertificatePassword)
				? new X509Certificate2(secureChannel.ClientCertificateReference)
				: new X509Certificate2(
					secureChannel.ClientCertificateReference,
					secureChannel.ClientCertificatePassword);
#pragma warning restore SYSLIB0057

			handler.ClientCertificates.Add(cert);
		}

		return handler;
	}

	public void Apply(HttpRequestMessage request, string body)
	{
		var secureChannel = _sessionStore.Get()?.SecureChannel;
		if (secureChannel == null)
		{
			return;
		}

		request.Headers.TryAddWithoutValidation("x-secure-channel-code", secureChannel.Code);
		request.Headers.TryAddWithoutValidation("x-secure-channel-auth-type", secureChannel.AuthenticationType);

		var nonce = Guid.NewGuid().ToString("N");
		var timestamp = DateTimeOffset.UtcNow.ToString("O");

		if (secureChannel.RequireTimestampValidation || secureChannel.ReplayProtectionEnabled)
		{
			request.Headers.TryAddWithoutValidation("x-secure-timestamp", timestamp);
		}

		if (secureChannel.RequireNonceValidation || secureChannel.ReplayProtectionEnabled)
		{
			request.Headers.TryAddWithoutValidation("x-secure-nonce", nonce);
		}

		var authType = (secureChannel.AuthenticationType ?? "NONE").Trim().ToUpperInvariant();
		var parameters = secureChannel.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		switch (authType)
		{
			case "API_KEY":
				if (parameters.TryGetValue("API_KEY", out var apiKey) && !string.IsNullOrWhiteSpace(apiKey))
				{
					request.Headers.TryAddWithoutValidation("x-secure-api-key", apiKey);
				}
				break;

			case "BASIC_AUTH":
				if (parameters.TryGetValue("USERNAME", out var username) &&
					parameters.TryGetValue("PASSWORD", out var password))
				{
					var raw = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
					request.Headers.TryAddWithoutValidation("x-secure-authorization", $"Basic {raw}");
				}
				break;

			case "BEARER_TOKEN":
			case "JWT":
			case "OAUTH2":
				if (parameters.TryGetValue("TOKEN", out var token) && !string.IsNullOrWhiteSpace(token))
				{
					request.Headers.TryAddWithoutValidation("x-secure-authorization", $"Bearer {token}");
				}
				else if (parameters.TryGetValue("ACCESS_TOKEN", out var accessToken) && !string.IsNullOrWhiteSpace(accessToken))
				{
					request.Headers.TryAddWithoutValidation("x-secure-authorization", $"Bearer {accessToken}");
				}
				break;

			case "HMAC":
				if (parameters.TryGetValue("SHARED_SECRET", out var sharedSecret) && !string.IsNullOrWhiteSpace(sharedSecret))
				{
					var payload = string.Join("\n",
						request.Method.Method.ToUpperInvariant(),
						request.RequestUri?.PathAndQuery ?? "/",
						timestamp,
						nonce,
						body ?? string.Empty);

					using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(sharedSecret));
					var signature = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));
					request.Headers.TryAddWithoutValidation("x-secure-signature", signature);
				}
				break;
		}
	}
}
