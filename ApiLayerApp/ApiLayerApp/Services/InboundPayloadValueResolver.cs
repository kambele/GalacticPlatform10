using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services;

public class InboundPayloadValueResolver : IInboundPayloadValueResolver
{
	private readonly IDbConnection _db;

	public InboundPayloadValueResolver(IDbConnection db)
	{
		_db = db;
	}

	public async Task<string?> ResolveAsync(
		string? expression,
		InboundPayloadDataContext context,
		CancellationToken cancellationToken = default)
	{
		if (string.IsNullOrWhiteSpace(expression))
			return null;

		expression = expression.Trim();

		if (expression.StartsWith("STATIC:", StringComparison.OrdinalIgnoreCase))
			return expression["STATIC:".Length..];

		if (expression.Equals("EMPTY", StringComparison.OrdinalIgnoreCase))
			return string.Empty;

		if (expression.Equals("NOW:UTC", StringComparison.OrdinalIgnoreCase))
			return DateTime.UtcNow.ToString("O");

		if (expression.Equals("GUID:NEW", StringComparison.OrdinalIgnoreCase))
			return Guid.NewGuid().ToString("D");

		if (expression.StartsWith("PAYLOAD:", StringComparison.OrdinalIgnoreCase))
		{
			var key = NormalizePayloadKey(expression["PAYLOAD:".Length..]);
			return ConvertToString(context.GetValue(key));
		}

		if (expression.StartsWith("COLUMN:", StringComparison.OrdinalIgnoreCase))
		{
			var key = NormalizePayloadKey(expression["COLUMN:".Length..]);
			return ConvertToString(context.GetValue(key));
		}

		if (expression.StartsWith("SQL:", StringComparison.OrdinalIgnoreCase))
		{
			var sqlTemplate = expression["SQL:".Length..];
			var sql = await ResolveTemplateDirectivesAsync(sqlTemplate, context, cancellationToken);

			var result = await _db.ExecuteScalarAsync(
				new CommandDefinition(sql, cancellationToken: cancellationToken));

			return ConvertToString(result);
		}

		if (expression.StartsWith("EXPR:", StringComparison.OrdinalIgnoreCase))
		{
			var template = expression["EXPR:".Length..];
			return await ResolveTemplateDirectivesAsync(template, context, cancellationToken);
		}

		if (expression.Contains("{{", StringComparison.Ordinal))
			return await ResolveTemplateDirectivesAsync(expression, context, cancellationToken);

		return expression;
	}

	private async Task<string> ResolveTemplateDirectivesAsync(
		string template,
		InboundPayloadDataContext context,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(template))
			return string.Empty;

		var result = template;

		for (var i = 0; i < 10; i++)
		{
			var matches = Regex.Matches(result, @"\{\{(.*?)\}\}");

			if (matches.Count == 0)
				break;

			var updated = result;

			foreach (Match match in matches.Cast<Match>().Reverse())
			{
				var token = match.Groups[1].Value.Trim();
				var resolved = await ResolveTokenAsync(token, context, cancellationToken) ?? string.Empty;

				updated = updated[..match.Index]
						  + resolved
						  + updated[(match.Index + match.Length)..];
			}

			if (updated == result)
				break;

			result = updated;
		}

		return result;
	}

	private async Task<string?> ResolveTokenAsync(
		string token,
		InboundPayloadDataContext context,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(token))
			return string.Empty;

		if (token.StartsWith("STATIC:", StringComparison.OrdinalIgnoreCase))
			return token["STATIC:".Length..];

		if (token.Equals("EMPTY", StringComparison.OrdinalIgnoreCase))
			return string.Empty;

		if (token.Equals("NOW:UTC", StringComparison.OrdinalIgnoreCase))
			return DateTime.UtcNow.ToString("O");

		if (token.Equals("GUID:NEW", StringComparison.OrdinalIgnoreCase))
			return Guid.NewGuid().ToString("D");

		if (token.StartsWith("PAYLOAD:", StringComparison.OrdinalIgnoreCase))
		{
			var key = NormalizePayloadKey(token["PAYLOAD:".Length..]);
			return ConvertToString(context.GetValue(key));
		}

		if (token.StartsWith("COLUMN:", StringComparison.OrdinalIgnoreCase))
		{
			var key = NormalizePayloadKey(token["COLUMN:".Length..]);
			return ConvertToString(context.GetValue(key));
		}

		if (token.StartsWith("SQL:", StringComparison.OrdinalIgnoreCase))
		{
			var sqlTemplate = token["SQL:".Length..];
			var sql = await ResolveTemplateDirectivesAsync(sqlTemplate, context, cancellationToken);

			var result = await _db.ExecuteScalarAsync(
				new CommandDefinition(sql, cancellationToken: cancellationToken));

			return ConvertToString(result);
		}

		if (token.StartsWith("EXPR:", StringComparison.OrdinalIgnoreCase))
		{
			var exprTemplate = token["EXPR:".Length..];
			return await ResolveTemplateDirectivesAsync(exprTemplate, context, cancellationToken);
		}

		var normalizedKey = NormalizePayloadKey(token);
		return ConvertToString(context.GetValue(normalizedKey));
	}

	private static string NormalizePayloadKey(string value)
	{
		return value.Trim()
			.Replace("$.", "")
			.Replace(".", "_")
			.Replace("[", "_")
			.Replace("]", "");
	}

	private static string? ConvertToString(object? value)
	{
		if (value == null || value == DBNull.Value)
			return null;

		return value switch
		{
			DateTime dt => dt.ToString("O"),
			DateTimeOffset dto => dto.ToString("O"),
			bool b => b ? "true" : "false",
			decimal d => d.ToString(CultureInfo.InvariantCulture),
			double d => d.ToString(CultureInfo.InvariantCulture),
			float f => f.ToString(CultureInfo.InvariantCulture),
			_ => value.ToString()
		};
	}
}