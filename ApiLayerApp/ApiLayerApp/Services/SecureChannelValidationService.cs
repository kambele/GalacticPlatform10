using System.Net;
using System.Security.Cryptography;
using System.Text;
using ApiLayerApp.ModelView;
using Microsoft.Extensions.Caching.Memory;

namespace ApiLayerApp.Services
{
	public sealed class SecureChannelValidationService : ISecureChannelValidationService
	{
		private readonly IMemoryCache _memoryCache;

		public SecureChannelValidationService(IMemoryCache memoryCache)
		{
			_memoryCache = memoryCache;
		}

		public Task<AuthenticationResult> ValidateAsync(
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken = default)
		{
			if (!profile.SecureChannelId.HasValue)
			{
				return Task.FromResult(Success());
			}

			if (!profile.SecureChannelIsActive)
			{
				return Task.FromResult(Fail("Configured secure channel is inactive."));
			}

			if (!string.Equals(
				context.Request.Headers["x-secure-channel-code"].ToString(),
				profile.SecureChannelCode,
				StringComparison.OrdinalIgnoreCase))
			{
				return Task.FromResult(Fail("Secure channel code is missing or invalid."));
			}

			if (string.Equals(profile.SecureChannelTransportMode, "TLS", StringComparison.OrdinalIgnoreCase) &&
				!context.Request.IsHttps &&
				!string.Equals(context.Request.Headers["x-forwarded-proto"].ToString(), "https", StringComparison.OrdinalIgnoreCase))
			{
				return Task.FromResult(Fail("Secure channel requires HTTPS/TLS."));
			}

			var authType = (profile.SecureChannelAuthTypeCode ?? "NONE").Trim().ToUpperInvariant();
			var authResult = ValidateSecureAuth(authType, profile, context);
			if (!authResult.IsAuthenticated)
			{
				return Task.FromResult(authResult);
			}

			var timestampResult = ValidateTimestamp(profile, context);
			if (!timestampResult.IsAuthenticated)
			{
				return Task.FromResult(timestampResult);
			}

			var nonceResult = ValidateNonce(profile, context);
			if (!nonceResult.IsAuthenticated)
			{
				return Task.FromResult(nonceResult);
			}

			var ipResult = ValidateIp(profile, context);
			if (!ipResult.IsAuthenticated)
			{
				return Task.FromResult(ipResult);
			}

			return Task.FromResult(Success());
		}

		private AuthenticationResult ValidateSecureAuth(
			string authType,
			ProviderEndpointAuthProfile profile,
			HttpContext context)
		{
			switch (authType)
			{
				case "NONE":
				case "":
					return Success();

				case "API_KEY":
					return string.Equals(
						context.Request.Headers["x-secure-api-key"].ToString(),
						profile.SecureChannelApiKey ?? profile.SecureChannelSecret,
						StringComparison.Ordinal)
						? Success()
						: Fail("Secure channel API key is invalid.");

				case "BASIC_AUTH":
					var basic = context.Request.Headers["x-secure-authorization"].ToString();
					if (!basic.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
						return Fail("Secure channel basic authorization header is missing.");

					var decoded = Encoding.UTF8.GetString(
						Convert.FromBase64String(basic["Basic ".Length..].Trim()));

					return string.Equals(decoded, $"{profile.SecureChannelUsername}:{profile.SecureChannelPassword}", StringComparison.Ordinal)
						? Success()
						: Fail("Secure channel basic credentials are invalid.");

				case "BEARER_TOKEN":
				case "JWT":
				case "OAUTH2":
					var bearer = context.Request.Headers["x-secure-authorization"].ToString();
					if (!bearer.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
						return Fail("Secure channel bearer authorization header is missing.");

					var token = bearer["Bearer ".Length..].Trim();
					return string.Equals(token, profile.SecureChannelSecret, StringComparison.Ordinal)
						? Success()
						: Fail("Secure channel bearer token is invalid.");

				case "HMAC":
					var provided = context.Request.Headers["x-secure-signature"].ToString();
					if (string.IsNullOrWhiteSpace(provided) || string.IsNullOrWhiteSpace(profile.SecureChannelSecret))
						return Fail("Secure channel signature is missing.");

					context.Request.EnableBuffering();

					using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
					{
						var body = reader.ReadToEnd();
						context.Request.Body.Position = 0;

						var canonical = string.Join("\n",
							context.Request.Method.ToUpperInvariant(),
							context.Request.Path + context.Request.QueryString,
							context.Request.Headers["x-secure-timestamp"].ToString(),
							context.Request.Headers["x-secure-nonce"].ToString(),
							body);

						using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(profile.SecureChannelSecret));
						var expected = Convert.ToHexString(hmac.ComputeHash(Encoding.UTF8.GetBytes(canonical)));

						return string.Equals(provided, expected, StringComparison.OrdinalIgnoreCase)
							? Success()
							: Fail("Secure channel HMAC signature is invalid.");
					}

				default:
					return Fail($"Secure channel authentication type '{authType}' is not supported.");
			}
		}

		private AuthenticationResult ValidateTimestamp(
			ProviderEndpointAuthProfile profile,
			HttpContext context)
		{
			if (!profile.SecureChannelRequireTimestampValidation &&
				!profile.SecureChannelReplayProtectionEnabled)
			{
				return Success();
			}

			if (!DateTimeOffset.TryParse(context.Request.Headers["x-secure-timestamp"].ToString(), out var timestamp))
			{
				return Fail("Secure channel timestamp is missing or invalid.");
			}

			var skew = profile.SecureChannelAllowedSkewSeconds <= 0 ? 60 : profile.SecureChannelAllowedSkewSeconds;
			var delta = Math.Abs((DateTimeOffset.UtcNow - timestamp).TotalSeconds);

			return delta <= skew
				? Success()
				: Fail("Secure channel timestamp is outside the allowed clock skew.");
		}

		private AuthenticationResult ValidateNonce(
			ProviderEndpointAuthProfile profile,
			HttpContext context)
		{
			if (!profile.SecureChannelRequireNonceValidation &&
				!profile.SecureChannelReplayProtectionEnabled)
			{
				return Success();
			}

			var nonce = context.Request.Headers["x-secure-nonce"].ToString();
			if (string.IsNullOrWhiteSpace(nonce))
			{
				return Fail("Secure channel nonce is missing.");
			}

			if (!profile.SecureChannelReplayProtectionEnabled)
			{
				return Success();
			}

			var cacheKey = $"secure-channel-nonce:{profile.SecureChannelCode}:{nonce}";
			if (_memoryCache.TryGetValue(cacheKey, out _))
			{
				return Fail("Secure channel nonce replay detected.");
			}

			var ttl = profile.SecureChannelSessionTimeoutSeconds <= 0
				? TimeSpan.FromMinutes(5)
				: TimeSpan.FromSeconds(profile.SecureChannelSessionTimeoutSeconds);

			_memoryCache.Set(cacheKey, true, ttl);
			return Success();
		}

		private AuthenticationResult ValidateIp(
			ProviderEndpointAuthProfile profile,
			HttpContext context)
		{
			if (!profile.SecureChannelIpRestrictionEnabled || string.IsNullOrWhiteSpace(profile.SecureChannelAllowedIpRanges))
			{
				return Success();
			}

			var remoteIp = ResolveRemoteIp(context);

			if (string.IsNullOrWhiteSpace(remoteIp))
			{
				return Fail("Could not resolve remote IP for secure channel validation.");
			}

			if (!IPAddress.TryParse(remoteIp, out var remoteAddress))
			{
				return Fail("Remote IP is invalid for secure channel validation.");
			}

			var allowed = profile.SecureChannelAllowedIpRanges
				.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

			return allowed.Any(x => IsAllowedIpEntryMatch(x, remoteAddress))
				? Success()
				: Fail("Remote IP is not allowed for this secure channel.");
		}

		private static string? ResolveRemoteIp(HttpContext context)
		{
			var forwardedFor = context.Request.Headers["x-forwarded-for"].ToString();
			var candidate = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.FirstOrDefault();

			candidate ??= context.Request.Headers["x-real-ip"].ToString();
			candidate ??= context.Request.Headers["cf-connecting-ip"].ToString();
			candidate ??= context.Connection.RemoteIpAddress?.ToString();

			if (string.IsNullOrWhiteSpace(candidate) &&
				(context.Request.Host.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
				 context.Request.Host.Host.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase)))
			{
				candidate = "127.0.0.1";
			}

			return NormalizeIpCandidate(candidate);
		}

		private static string? NormalizeIpCandidate(string? candidate)
		{
			if (string.IsNullOrWhiteSpace(candidate))
			{
				return null;
			}

			var value = candidate.Trim();

			if (IPAddress.TryParse(value, out var directAddress))
			{
				return NormalizeAddress(directAddress).ToString();
			}

			if (Uri.CheckHostName(value) == UriHostNameType.IPv6)
			{
				return IPAddress.Parse(value).ToString();
			}

			if (value.Count(x => x == ':') == 1)
			{
				var parts = value.Split(':', 2, StringSplitOptions.TrimEntries);
				if (IPAddress.TryParse(parts[0], out var addressWithoutPort))
				{
					return NormalizeAddress(addressWithoutPort).ToString();
				}
			}

			if (value.StartsWith("[", StringComparison.Ordinal) && value.Contains("]:", StringComparison.Ordinal))
			{
				var endBracketIndex = value.IndexOf(']');
				if (endBracketIndex > 1)
				{
					var ipv6 = value[1..endBracketIndex];
					if (IPAddress.TryParse(ipv6, out var ipv6Address))
					{
						return NormalizeAddress(ipv6Address).ToString();
					}
				}
			}

			return value;
		}

		private static bool IsAllowedIpEntryMatch(string allowedEntry, IPAddress remoteAddress)
		{
			if (string.IsNullOrWhiteSpace(allowedEntry))
			{
				return false;
			}

			var value = allowedEntry.Trim();

			if (value.Contains('/'))
			{
				return IsCidrMatch(value, remoteAddress);
			}

			if (value.Contains('-'))
			{
				return IsRangeMatch(value, remoteAddress);
			}

			if (!IPAddress.TryParse(value, out var allowedAddress))
			{
				return false;
			}

			return NormalizeAddress(allowedAddress).Equals(NormalizeAddress(remoteAddress));
		}

		private static bool IsCidrMatch(string cidr, IPAddress remoteAddress)
		{
			var parts = cidr.Split('/', 2, StringSplitOptions.TrimEntries);
			if (parts.Length != 2 ||
				!IPAddress.TryParse(parts[0], out var networkAddress) ||
				!int.TryParse(parts[1], out var prefixLength))
			{
				return false;
			}

			var normalizedNetwork = NormalizeAddress(networkAddress);
			var normalizedRemote = NormalizeAddress(remoteAddress);
			if (normalizedNetwork.AddressFamily != normalizedRemote.AddressFamily)
			{
				return false;
			}

			var addressBytes = normalizedNetwork.GetAddressBytes();
			var remoteBytes = normalizedRemote.GetAddressBytes();
			var maxPrefixLength = addressBytes.Length * 8;

			if (prefixLength < 0 || prefixLength > maxPrefixLength)
			{
				return false;
			}

			var fullBytes = prefixLength / 8;
			var remainingBits = prefixLength % 8;

			for (var i = 0; i < fullBytes; i++)
			{
				if (addressBytes[i] != remoteBytes[i])
				{
					return false;
				}
			}

			if (remainingBits == 0)
			{
				return true;
			}

			var mask = (byte)(0xFF << (8 - remainingBits));
			return (addressBytes[fullBytes] & mask) == (remoteBytes[fullBytes] & mask);
		}

		private static bool IsRangeMatch(string range, IPAddress remoteAddress)
		{
			var parts = range.Split('-', 2, StringSplitOptions.TrimEntries);
			if (parts.Length != 2 ||
				!IPAddress.TryParse(parts[0], out var startAddress) ||
				!IPAddress.TryParse(parts[1], out var endAddress))
			{
				return false;
			}

			var normalizedStart = NormalizeAddress(startAddress);
			var normalizedEnd = NormalizeAddress(endAddress);
			var normalizedRemote = NormalizeAddress(remoteAddress);

			if (normalizedStart.AddressFamily != normalizedEnd.AddressFamily ||
				normalizedStart.AddressFamily != normalizedRemote.AddressFamily)
			{
				return false;
			}

			var startBytes = normalizedStart.GetAddressBytes();
			var endBytes = normalizedEnd.GetAddressBytes();
			var remoteBytes = normalizedRemote.GetAddressBytes();

			return CompareBytes(remoteBytes, startBytes) >= 0 &&
				CompareBytes(remoteBytes, endBytes) <= 0;
		}

		private static IPAddress NormalizeAddress(IPAddress address)
		{
			return address.IsIPv4MappedToIPv6
				? address.MapToIPv4()
				: address;
		}

		private static int CompareBytes(byte[] left, byte[] right)
		{
			for (var i = 0; i < Math.Min(left.Length, right.Length); i++)
			{
				var comparison = left[i].CompareTo(right[i]);
				if (comparison != 0)
				{
					return comparison;
				}
			}

			return left.Length.CompareTo(right.Length);
		}

		private static AuthenticationResult Success() => new()
		{
			IsAuthenticated = true,
			Message = "Authenticated"
		};

		private static AuthenticationResult Fail(string message) => new()
		{
			IsAuthenticated = false,
			Message = message
		};
	}
}
