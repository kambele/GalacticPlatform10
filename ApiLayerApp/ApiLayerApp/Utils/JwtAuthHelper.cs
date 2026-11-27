using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiLayerApp.Utils
{
	using Microsoft.IdentityModel.Tokens;


	public static class JwtAuthHelper
	{
		public static ClaimsPrincipal? ValidateJwt(
			string token,
			string issuer,
			string audience,
			string signingKey)
		{
			var tokenHandler = new JwtSecurityTokenHandler();

			var parameters = new TokenValidationParameters
			{
				ValidateIssuer = true,
				ValidIssuer = issuer,

				ValidateAudience = true,
				ValidAudience = audience,

				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),

				ValidateLifetime = true,
				ClockSkew = TimeSpan.FromMinutes(2)
			};

			try
			{
				return tokenHandler.ValidateToken(token, parameters, out _);
			}
			catch
			{
				return null;
			}
		}
	}
}
