using System.Security.Cryptography;
using System.Text;

namespace ApiLayerApp.Utils
{


	public static class HmacAuthHelper
	{
		public static string ComputeBodyHashBase64(string body)
		{
			var bytes = Encoding.UTF8.GetBytes(body ?? string.Empty);
			var hash = SHA256.HashData(bytes);
			return Convert.ToBase64String(hash);
		}

		public static string BuildSigningPayload(
			string partyType,
			string partyCode,
			string clientCode,
			string timestamp,
			string nonce,
			string httpMethod,
			string path,
			string bodyHash)
		{
			return string.Join('\n', new[]
			{
			partyType ?? string.Empty,
			partyCode ?? string.Empty,
			clientCode ?? string.Empty,
			timestamp ?? string.Empty,
			nonce ?? string.Empty,
			httpMethod?.ToUpperInvariant() ?? string.Empty,
			path ?? string.Empty,
			bodyHash ?? string.Empty
		});
		}

		public static string ComputeHmacSha256Base64(string secret, string payload)
		{
			var key = Encoding.UTF8.GetBytes(secret);
			var data = Encoding.UTF8.GetBytes(payload);

			using var hmac = new HMACSHA256(key);
			return Convert.ToBase64String(hmac.ComputeHash(data));
		}

		public static bool FixedTimeEquals(string left, string right)
		{
			var a = Encoding.UTF8.GetBytes(left ?? string.Empty);
			var b = Encoding.UTF8.GetBytes(right ?? string.Empty);
			return CryptographicOperations.FixedTimeEquals(a, b);
		}
	}
}
