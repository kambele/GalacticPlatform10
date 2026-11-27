using System.Data;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public sealed class ClientLoginContextService : IClientLoginContextService
	{
		private readonly IDbConnection _db;

		public ClientLoginContextService(IDbConnection db)
		{
			_db = db;
		}

		public async Task<ClientLoginResponse> BuildAsync(
			long clientEndpointId,
			Guid clientId,
			string authenticationType,
			string correlationId,
			CancellationToken cancellationToken = default)
		{
			var client = await _db.QueryFirstOrDefaultAsync<ClientSummaryDto>(
				new CommandDefinition(@"
SELECT TOP 1
    c.id AS Id,
    c.reference AS Code,
    c.client_name AS Name
FROM clients c
WHERE c.id = @ClientId
", new { ClientId = clientId }, cancellationToken: cancellationToken));

			var endpoint = await _db.QueryFirstOrDefaultAsync<ClientEndpointLoginSummaryDto>(
				new CommandDefinition(@"
SELECT TOP 1
    ce.id AS Id,
    ce.code AS Code,
    ce.name AS Name,
    ce.base_url AS BaseUrl,
    ce.path AS Path,
    ce.http_method AS HttpMethod,
    ce.content_type AS ContentType
FROM client_endpoints ce
WHERE ce.id = @ClientEndpointId
", new { ClientEndpointId = clientEndpointId }, cancellationToken: cancellationToken));

			return new ClientLoginResponse
			{
				Authenticated = true,
				Message = "Authenticated",
				AuthenticationType = authenticationType,
				CorrelationId = correlationId,
				Client = client,
				ClientEndpointProfile = endpoint
			};
		}
	}
}
