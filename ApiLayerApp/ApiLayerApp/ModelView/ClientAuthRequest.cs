namespace ApiLayerApp.ModelView
{
	public class ClientAuthRequest
	{
		public string ClientReference { get; set; } = string.Empty;
		public string EndpointCode { get; set; } = string.Empty;
		public string AuthenticationType { get; set; } = string.Empty;
		public string ApiKey { get; set; } = string.Empty;
		public string Token { get; set; } = string.Empty;
		public string Nonce { get; set; } = string.Empty;
		public long Timestamp { get; set; }
		public string Signature { get; set; } = string.Empty;
		public string Environment { get; set; } = string.Empty;
	}
	public class AuthConfigurationResponse
	{
		public bool Authenticated { get; set; }
		public string Message { get; set; }
		public string AccessToken { get; set; }
		public DateTime? ExpiresAtUtc { get; set; }

		public string PartyType { get; set; }   // PROVIDER / CLIENT
		public string PartyCode { get; set; }
		public string ClientCode { get; set; }
		public string Environment { get; set; }

		public SecurityConfigurationDto Security { get; set; }
		public PayloadConfigurationDto Payload { get; set; }
		public RoutingConfigurationDto Routing { get; set; }
		public RetryConfigurationDto Retry { get; set; }
		public Dictionary<string, object> Metadata { get; set; }

		public class SecurityConfigurationDto
		{
			public string AuthenticationType { get; set; }
			public bool RequireMutualTls { get; set; }
			public bool RequireSignature { get; set; }
			public bool RequireEncryption { get; set; }
			public bool RequireTimestampValidation { get; set; }
			public bool RequireNonceValidation { get; set; }
			public int AllowedClockSkewSeconds { get; set; }
			public string SigningMode { get; set; }
			public string EncryptionMode { get; set; }
		}
		public class PayloadConfigurationDto
		{
			public string ContentType { get; set; }
			public string FormatType { get; set; }       // JSON/XML/CSV
			public string SchemaVersion { get; set; }
			public string RootNode { get; set; }
			public bool HasHeaderRow { get; set; }
			public List<PayloadHeaderDto> RequiredHeaders { get; set; }
			public List<PayloadFieldDto> Fields { get; set; }
		}
		public class RoutingConfigurationDto
		{
			public string RouteMode { get; set; }        // DIRECT / VIA_L3
			public string TargetRecipientCode { get; set; }
			public string TargetEndpointCode { get; set; }
		}

		public class RetryConfigurationDto
		{
			public string RetryStrategy { get; set; }
			public int MaxAttempts { get; set; }
			public int InitialDelaySeconds { get; set; }
			public int MaxDelaySeconds { get; set; }
		}

		public class PayloadIngestRequest
		{
			public string PartyType { get; set; }         // PROVIDER / CLIENT / L3
			public string PartyCode { get; set; }
			public string ClientCode { get; set; }
			public string Environment { get; set; }

			public string ContentType { get; set; }
			public string PayloadFormatCode { get; set; }
			public string SchemaVersion { get; set; }

			public Dictionary<string, string> Headers { get; set; }
			public string PayloadBody { get; set; }

			public string IdempotencyKey { get; set; }
			public string CorrelationId { get; set; }
			public string TraceId { get; set; }
		}

		public class PayloadIngestResponse
		{
			public bool Accepted { get; set; }
			public string Message { get; set; }
			public string RawNotificationId { get; set; }
			public string PaymentEventId { get; set; }
			public string Status { get; set; }
			public string CorrelationId { get; set; }
			public DateTime ReceivedAtUtc { get; set; }
		}
		public class PayloadHeaderDto
		{
			public string HeaderName { get; set; }

			public string HeaderType { get; set; }
			// AUTHENTICATION; SECURITY; TRACE; IDEMPOTENCY; CONTENT; CUSTOM

			public bool Required { get; set; }

			public bool Sensitive { get; set; }

			public string ValueSource { get; set; }
			// STATIC; SYSTEM; EXPRESSION; KEY_VAULT; REQUEST_CONTEXT

			public string DefaultValue { get; set; }

			public string KeyVaultReference { get; set; }

			public string ValidationRule { get; set; }

			public int? SortOrder { get; set; }

			public string Description { get; set; }
		}
		public class PayloadFieldDto
		{
			public string Name { get; set; }

			public string Code { get; set; }

			public string DisplayName { get; set; }

			public string Path { get; set; }
			// JSONPath / XPath / column name

			public string NodeType { get; set; }
			// PROPERTY; ATTRIBUTE; ELEMENT; COLUMN; ARRAY_ITEM; OBJECT

			public string DataType { get; set; }
			// STRING; INT; DECIMAL; BOOLEAN; DATE; DATETIME; OBJECT; ARRAY

			public int? Length { get; set; }

			public int? Precision { get; set; }

			public int? Scale { get; set; }

			public bool Required { get; set; }

			public bool IsKey { get; set; }

			public string DefaultValue { get; set; }

			public string FormatRule { get; set; }
			// e.g. yyyy-MM-dd, regex, etc.

			public string EnumValues { get; set; }
			// e.g. "SUCCESS;FAILED;PENDING"

			public int? SortOrder { get; set; }

			public string Description { get; set; }

			public List<PayloadFieldDto> Children { get; set; }
			// For nested JSON/XML structures
		}
	}
}
