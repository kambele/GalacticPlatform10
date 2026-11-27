using System.Data;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public class PayloadRendererService : IPayloadRendererService
	{
		private readonly IDbConnection _db;
		private readonly IPayloadDataContextService _contextService;
		private readonly IPayloadValueResolver _valueResolver;

		public PayloadRendererService(
			IDbConnection db,
			IPayloadDataContextService contextService,
			IPayloadValueResolver valueResolver)
		{
			_db = db;
			_contextService = contextService;
			_valueResolver = valueResolver;
		}

		public async Task<RenderedPayloadResult> RenderAsync(
			long paymentEventId,
			long clientEndpointId,
			CancellationToken cancellationToken = default)
		{
			var endpoint = await _db.QueryFirstOrDefaultAsync<ClientEndpointRenderInfo>(
				new CommandDefinition(@"
SELECT TOP 1
    ce.id AS Id,
    ce.content_type AS ContentType,
    ce.payload_format AS PayloadFormat
FROM client_endpoints ce
WHERE ce.id = @Id
  AND ISNULL(ce.is_deleted, 0) = 0
", new { Id = clientEndpointId }, cancellationToken: cancellationToken));

			if (endpoint == null)
				throw new InvalidOperationException("Client endpoint not found.");

			if (!endpoint.PayloadFormat.HasValue)
				throw new InvalidOperationException("Client endpoint has no payload format.");

			var format = await _db.QueryFirstOrDefaultAsync<PayloadFormatInfo>(
				new CommandDefinition(@"
SELECT TOP 1
    pf.id AS Id,
    pf.name AS Name,
    pf.code AS Code,
    pf.format_type AS FormatType,
    pf.payload_direction AS PayloadDirection,
    pf.usage_scope AS UsageScope,
    pf.content_type AS ContentType,
    pf.schema_version AS SchemaVersion,
    pf.root_node AS RootNode,
    pf.encoding AS Encoding,
    pf.delimiter AS Delimiter,
    pf.quote_character AS QuoteCharacter,
    pf.escape_character AS EscapeCharacter,
    pf.line_terminator AS LineTerminator,
    pf.has_header_row AS HasHeaderRow,
    pf.supports_array AS SupportsArray,
    pf.supports_compression AS SupportsCompression,
    pf.compression_type AS CompressionType,
    pf.status AS Status,
    pf.is_default AS IsDefault,
    pf.is_active AS IsActive,
    pf.payload AS Payload
FROM payload_formats pf
WHERE pf.id = @Id
  AND ISNULL(pf.is_deleted, 0) = 0
  AND ISNULL(pf.is_active, 1) = 1
", new { Id = endpoint.PayloadFormat.Value }, cancellationToken: cancellationToken));

			if (format == null)
				throw new InvalidOperationException("Payload format not found.");

			var headers = (await _db.QueryAsync<PayloadFormatHeaderInfo>(
				new CommandDefinition(@"
SELECT
    pfh.id AS Id,
    pfh.payload_format AS PayloadFormat,
    pfh.header_name AS HeaderName,
    pfh.header_value_type AS HeaderValueType,
    pfh.default_value AS DefaultValue,
    pfh.required AS Required,
    pfh.sensitive AS Sensitive,
    pfh.validation_rule AS ValidationRule,
    pfh.sort_order AS SortOrder,
    pfh.is_active AS IsActive,
    pfh.description AS Description
FROM payload_format_headers pfh
WHERE pfh.payload_format = @PayloadFormat
  AND ISNULL(pfh.is_deleted, 0) = 0
  AND ISNULL(pfh.is_active, 1) = 1
ORDER BY ISNULL(pfh.sort_order, 999999), pfh.id
", new { PayloadFormat = format.Id }, cancellationToken: cancellationToken))).ToList();

			var fields = (await _db.QueryAsync<PayloadFormatFieldInfo>(
				new CommandDefinition(@"
SELECT
    pff.id AS Id,
    pff.payload_format AS PayloadFormat,
    pff.parent_field AS ParentField,
    pff.field_name AS FieldName,
    pff.field_code AS FieldCode,
    pff.display_name AS DisplayName,
    pff.field_path AS FieldPath,
    pff.node_type AS NodeType,
    pff.data_type AS DataType,
    pff.length AS Length,
    pff.precision AS Precision,
    pff.scale AS Scale,
    pff.required AS Required,
    pff.is_key AS IsKey,
    pff.default_value AS DefaultValue,
    pff.enum_values AS EnumValues,
    pff.format_rule AS FormatRule,
    pff.sort_order AS SortOrder,
    pff.is_active AS IsActive,
    pff.description AS Description
FROM payload_format_fields pff
WHERE pff.payload_format = @PayloadFormat
  AND ISNULL(pff.is_deleted, 0) = 0
  AND ISNULL(pff.is_active, 1) = 1
ORDER BY ISNULL(pff.sort_order, 999999), pff.id
", new { PayloadFormat = format.Id }, cancellationToken: cancellationToken))).ToList();

			var context = await _contextService.BuildAsync(
				paymentEventId,
				clientEndpointId,
				cancellationToken);

			var renderedHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

			foreach (var header in headers)
			{
				var value = await ResolveHeaderValueAsync(header, context, cancellationToken);

				if (header.Required && string.IsNullOrWhiteSpace(value))
					throw new InvalidOperationException($"Required header '{header.HeaderName}' resolved to empty.");

				if (!string.IsNullOrWhiteSpace(header.HeaderName) && value != null)
					renderedHeaders[header.HeaderName] = value;
			}

			string body;

			if (!string.IsNullOrWhiteSpace(format.Payload))
			{
				body = await RenderTemplateAsync(format, context, cancellationToken);
			}
			else
			{
				body = (format.FormatType ?? string.Empty).ToUpperInvariant() switch
				{
					"JSON" => await RenderJsonAsync(format, fields, context, cancellationToken),
					"XML" => await RenderXmlAsync(format, fields, context, cancellationToken),
					"TEXT" => await RenderDelimitedTextAsync(format, fields, context, cancellationToken),
					"CSV" => await RenderDelimitedTextAsync(format, fields, context, cancellationToken),
					"DELIMITED" => await RenderDelimitedTextAsync(format, fields, context, cancellationToken),
					_ => throw new NotSupportedException($"Unsupported format_type '{format.FormatType}'.")
				};
			}

			return new RenderedPayloadResult
			{
				Body = body,
				ContentType = !string.IsNullOrWhiteSpace(format.ContentType)
					? format.ContentType!
					: (endpoint.ContentType ?? "application/json"),
				Headers = renderedHeaders,
				FormatType = format.FormatType ?? string.Empty,
				RootNode = format.RootNode
			};
		}

		private async Task<string?> ResolveHeaderValueAsync(
			PayloadFormatHeaderInfo header,
			PayloadDataContext context,
			CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(header.DefaultValue))
				return null;

			var expression = BuildHeaderExpression(header);
			return await _valueResolver.ResolveAsync(expression, context, cancellationToken);
		}

		private static string BuildHeaderExpression(PayloadFormatHeaderInfo header)
		{
			var type = (header.HeaderValueType ?? string.Empty).Trim().ToUpperInvariant();
			var value = header.DefaultValue ?? string.Empty;

			return type switch
			{
				"STATIC" => $"STATIC:{value}",
				"COLUMN" => $"COLUMN:{value}",
				"EXPR" => $"EXPR:{value}",
				"SQL" => $"SQL:{value}",
				"NOW" => value.Equals("UTC", StringComparison.OrdinalIgnoreCase) ? "NOW:UTC" : $"STATIC:{value}",
				"GUID" => value.Equals("NEW", StringComparison.OrdinalIgnoreCase) ? "GUID:NEW" : $"STATIC:{value}",
				"EMPTY" => "EMPTY",
				_ => value
			};
		}

		private async Task<string> RenderTemplateAsync(
			PayloadFormatInfo format,
			PayloadDataContext context,
			CancellationToken cancellationToken)
		{
			var template = format.Payload ?? string.Empty;

			var resolved = await _valueResolver.ResolveAsync(
				$"EXPR:{template}",
				context,
				cancellationToken);

			return resolved ?? string.Empty;
		}

		private async Task<string> RenderJsonAsync(
			PayloadFormatInfo format,
			List<PayloadFormatFieldInfo> fields,
			PayloadDataContext context,
			CancellationToken cancellationToken)
		{
			var root = new Dictionary<string, object?>();

			foreach (var field in fields)
			{
				var resolved = await _valueResolver.ResolveAsync(
					field.DefaultValue,
					context,
					cancellationToken);

				if (field.Required && string.IsNullOrWhiteSpace(resolved))
					throw new InvalidOperationException($"Required field '{field.FieldName}' resolved to empty.");

				var path = field.FieldPath;
				if (string.IsNullOrWhiteSpace(path))
					continue;

				SetJsonPathValue(root, path, resolved);
			}

			return JsonSerializer.Serialize(root, new JsonSerializerOptions
			{
				WriteIndented = false
			});
		}

		private async Task<string> RenderXmlAsync(
			PayloadFormatInfo format,
			List<PayloadFormatFieldInfo> fields,
			PayloadDataContext context,
			CancellationToken cancellationToken)
		{
			var rootName = string.IsNullOrWhiteSpace(format.RootNode) ? "Root" : format.RootNode!;
			var docRoot = new XElement(rootName);

			foreach (var field in fields)
			{
				var resolved = await _valueResolver.ResolveAsync(
					field.DefaultValue,
					context,
					cancellationToken);

				if (field.Required && string.IsNullOrWhiteSpace(resolved))
					throw new InvalidOperationException($"Required field '{field.FieldName}' resolved to empty.");

				if (string.IsNullOrWhiteSpace(field.FieldPath))
					continue;

				SetXmlPathValue(docRoot, field.FieldPath!, resolved);
			}

			return new XDocument(docRoot).ToString(SaveOptions.DisableFormatting);
		}

		private async Task<string> RenderDelimitedTextAsync(
			PayloadFormatInfo format,
			List<PayloadFormatFieldInfo> fields,
			PayloadDataContext context,
			CancellationToken cancellationToken)
		{
			var delimiter = string.IsNullOrEmpty(format.Delimiter) ? "|" : format.Delimiter!;
			var quote = string.IsNullOrEmpty(format.QuoteCharacter) ? "\"" : format.QuoteCharacter!;
			var escape = string.IsNullOrEmpty(format.EscapeCharacter) ? "\\" : format.EscapeCharacter!;
			var lineTerminator = string.IsNullOrEmpty(format.LineTerminator) ? Environment.NewLine : format.LineTerminator!;

			var orderedFields = fields.OrderBy(x => x.SortOrder ?? int.MaxValue).ThenBy(x => x.Id).ToList();

			var values = new List<string>();
			foreach (var field in orderedFields)
			{
				var resolved = await _valueResolver.ResolveAsync(
					field.DefaultValue,
					context,
					cancellationToken) ?? string.Empty;

				if (field.Required && string.IsNullOrWhiteSpace(resolved))
					throw new InvalidOperationException($"Required field '{field.FieldName}' resolved to empty.");

				values.Add(EscapeDelimitedValue(resolved, delimiter, quote, escape));
			}

			if (format.HasHeaderRow == true)
			{
				var headerRow = string.Join(delimiter, orderedFields.Select(x => x.FieldCode ?? x.FieldName ?? string.Empty));
				var valueRow = string.Join(delimiter, values);
				return headerRow + lineTerminator + valueRow;
			}

			return string.Join(delimiter, values);
		}

		private static void SetJsonPathValue(Dictionary<string, object?> root, string path, string? value)
		{
			var normalized = path.Trim();
			if (normalized.StartsWith("$."))
				normalized = normalized[2..];
			if (normalized.StartsWith("$"))
				normalized = normalized[1..];

			var parts = normalized.Split('.', StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length == 0)
				return;

			Dictionary<string, object?> current = root;

			for (int i = 0; i < parts.Length - 1; i++)
			{
				if (!current.TryGetValue(parts[i], out var child) || child is not Dictionary<string, object?> next)
				{
					next = new Dictionary<string, object?>();
					current[parts[i]] = next;
				}

				current = next;
			}

			current[parts[^1]] = value;
		}

		private static void SetXmlPathValue(XElement root, string path, string? value)
		{
			var normalized = path.Trim().Trim('/');
			var parts = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);

			if (parts.Length == 0)
				return;

			XElement current = root;

			foreach (var part in parts)
			{
				var next = current.Element(part);
				if (next == null)
				{
					next = new XElement(part);
					current.Add(next);
				}

				current = next;
			}

			current.Value = value ?? string.Empty;
		}

		private static string EscapeDelimitedValue(string value, string delimiter, string quote, string escape)
		{
			var mustQuote = value.Contains(delimiter) || value.Contains('\n') || value.Contains('\r') || value.Contains(quote);
			if (!mustQuote)
				return value;

			var escaped = value.Replace(quote, escape + quote);
			return quote + escaped + quote;
		}

		private sealed class ClientEndpointRenderInfo
		{
			public long Id { get; set; }
			public string? ContentType { get; set; }
			public long? PayloadFormat { get; set; }
		}

		private sealed class PayloadFormatInfo
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? FormatType { get; set; }
			public string? PayloadDirection { get; set; }
			public string? UsageScope { get; set; }
			public string? ContentType { get; set; }
			public string? SchemaVersion { get; set; }
			public string? RootNode { get; set; }
			public string? Encoding { get; set; }
			public string? Delimiter { get; set; }
			public string? QuoteCharacter { get; set; }
			public string? EscapeCharacter { get; set; }
			public string? LineTerminator { get; set; }
			public bool? HasHeaderRow { get; set; }
			public bool? SupportsArray { get; set; }
			public bool? SupportsCompression { get; set; }
			public string? CompressionType { get; set; }
			public string? Status { get; set; }
			public bool? IsDefault { get; set; }
			public bool? IsActive { get; set; }
			public string? Payload { get; set; }
		}

		private sealed class PayloadFormatFieldInfo
		{
			public long Id { get; set; }
			public long? PayloadFormat { get; set; }
			public long? ParentField { get; set; }
			public string? FieldName { get; set; }
			public string? FieldCode { get; set; }
			public string? DisplayName { get; set; }
			public string? FieldPath { get; set; }
			public string? NodeType { get; set; }
			public string? DataType { get; set; }
			public int? Length { get; set; }
			public int? Precision { get; set; }
			public int? Scale { get; set; }
			public bool Required { get; set; }
			public bool? IsKey { get; set; }
			public string? DefaultValue { get; set; }
			public string? EnumValues { get; set; }
			public string? FormatRule { get; set; }
			public int? SortOrder { get; set; }
			public bool? IsActive { get; set; }
			public string? Description { get; set; }
		}

		private sealed class PayloadFormatHeaderInfo
		{
			public long Id { get; set; }
			public long? PayloadFormat { get; set; }
			public string? HeaderName { get; set; }
			public string? HeaderValueType { get; set; }
			public string? DefaultValue { get; set; }
			public bool Required { get; set; }
			public bool? Sensitive { get; set; }
			public string? ValidationRule { get; set; }
			public int? SortOrder { get; set; }
			public bool? IsActive { get; set; }
			public string? Description { get; set; }
		}
	}
}