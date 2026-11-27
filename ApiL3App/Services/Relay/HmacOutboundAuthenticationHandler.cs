using System.Security.Cryptography;
using System.Text;
using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class HmacOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "HMAC";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken)
	{
		var secret = endpoint.Authentication.SigningSecret ?? endpoint.Authentication.SecretReference;
		if (string.IsNullOrWhiteSpace(secret))
		{
			return Task.CompletedTask;
		}

		if (!string.IsNullOrWhiteSpace(endpoint.Authentication.ApiKey))
		{
			request.Headers.TryAddWithoutValidation("X-API-Key", endpoint.Authentication.ApiKey);
		}

		request.Headers.TryAddWithoutValidation("X-Signature", ComputeHmac(payload, secret));
		request.Headers.TryAddWithoutValidation("X-Timestamp", DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());

		return Task.CompletedTask;
	}

	private static string ComputeHmac(string payload, string secret)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
		var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
		return Convert.ToHexString(hash);
	}
}
