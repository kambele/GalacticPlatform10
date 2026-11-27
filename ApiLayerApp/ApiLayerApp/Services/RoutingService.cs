using System.Data;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public class RoutingService : IRoutingService
	{
		private readonly IDbConnection _db;

		public RoutingService(IDbConnection db)
		{
			_db = db;
		}

		public async Task<RoutingResult> RouteEventAsync(
			long paymentEventId,
			string? accountIdentifier = null,
			long? providerEndpointId = null,
			Guid? paymentChannelId = null,
			long? currencyId = null,
			CancellationToken cancellationToken = default)
		{
			var paymentEvent = await _db.QueryFirstOrDefaultAsync<PaymentEventRouteContext>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id,
    pe.event_id AS EventId,
    pe.provider AS Provider,
    pe.client AS Client,
	pe.client_account AS ClientAccount,
    pe.channel AS Channel,
    pe.payment_channel AS PaymentChannel,
    pe.event_type AS EventType,
    pe.currency AS Currency,
    pe.currency_id AS CurrencyID,
    pe.amount AS Amount,
    pe.status AS Status,
    pe.route_status AS RouteStatus,
    pe.delivery_status AS DeliveryStatus,
    pe.correlation_id AS CorrelationId,
    pe.trace_id AS TraceId,
    rn.provider_endpoint AS ProviderEndpoint
FROM payment_events pe
LEFT JOIN raw_notifications rn
    ON pe.raw_notification = rn.id
WHERE pe.id = @Id
", new { Id = paymentEventId }, cancellationToken: cancellationToken));

			if (paymentEvent == null)
			{
				return new RoutingResult
				{
					Status = "FAILED",
					Message = "Payment event not found.",
					PaymentEventId = paymentEventId
				};
			}

			if (!paymentEvent.Provider.HasValue)
			{
				await UpdatePaymentEventRouteFailureAsync(
					paymentEventId,
					"Payment event provider is null.",
					cancellationToken);

				return new RoutingResult
				{
					Status = "FAILED",
					Message = "Payment event provider is null.",
					PaymentEventId = paymentEventId
				};
			}

			var effectiveProviderEndpointId = providerEndpointId ?? paymentEvent.ProviderEndpoint;

			Guid? clientAccountId = paymentEvent.ClientAccount;

			if (!string.IsNullOrWhiteSpace(accountIdentifier))
			{
				clientAccountId = await _db.QueryFirstOrDefaultAsync<Guid?>(
					new CommandDefinition(@"
SELECT TOP 1 id
FROM client_accounts
WHERE id = @Client
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 1) = 1
", new
					{
						Client = paymentEvent.ClientAccount
					}, cancellationToken: cancellationToken));
			}

			var routes = (await _db.QueryAsync<ProviderClientRouteRow>(
				new CommandDefinition(@"
SELECT
    id,
    provider AS Provider,
    provider_endpoint AS ProviderEndpoint,
    client_account AS ClientAccount,
    client AS Client,
    route_name AS RouteName,
    route_code AS RouteCode,
    payment_channels AS PaymentChannels,
    currency_id AS CurrencyId,
    event_type AS EventType,
    currency AS Currency,
    minimum_amount AS MinimumAmount,
    maximum_amount AS MaximumAmount,
    priority AS Priority,
    default_route AS DefaultRoute,
    requires_layer_3 AS RequiresLayer3,
    target_client_endpoint AS TargetClientEndpoint,
    status AS Status,
    effective_from AS EffectiveFrom,
    effective_to AS EffectiveTo,
    is_active AS IsActive,
    is_deleted AS IsDeleted
FROM provider_client_routes
WHERE provider = @Provider
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 1) = 1

  AND (
        provider_endpoint IS NULL
        OR provider_endpoint = @ProviderEndpoint
      )

  AND (
        client_account IS NULL
        OR client_account = @ClientAccount
      )

  AND (
        payment_channels IS NULL
        OR payment_channels = @PaymentChannelId
      )

  AND (
        currency_id IS NULL
        OR currency_id = @CurrencyId
      )

  AND (
        event_type IS NULL
        OR event_type = @EventType
      )

  AND (
        currency IS NULL
        OR currency = ''
        OR currency = @Currency
      )

  AND (
        minimum_amount IS NULL
        OR @Amount >= minimum_amount
      )

  AND (
        maximum_amount IS NULL
        OR @Amount <= maximum_amount
      )



ORDER BY
    ISNULL(priority, 999999),
    ISNULL(default_route, 0) DESC,
    id
", new
				{
					Provider = paymentEvent.Provider.Value,
					ProviderEndpoint = effectiveProviderEndpointId,
					ClientAccount = clientAccountId,
					PaymentChannelId = paymentEvent.PaymentChannel,
					CurrencyId = paymentEvent.CurrencyID,
					EventType = paymentEvent.EventType,
					Currency = paymentEvent.Currency,
					Amount = paymentEvent.Amount
				}, cancellationToken: cancellationToken))).ToList();

			if (!routes.Any())
			{
				await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET route_status = 'NOT_MATCHED',
    status_reason = 'No active routing rule matched.',
    updated_at = GETDATE()
WHERE id = @Id
", new { Id = paymentEventId }, cancellationToken: cancellationToken));

				return new RoutingResult
				{
					Status = "NOT_MATCHED",
					Message = "No active routing rule matched this payment event.",
					PaymentEventId = paymentEventId
				};
			}

			var selectedRoute = routes.First();

			if (!selectedRoute.Client.HasValue)
			{
				await UpdatePaymentEventRouteFailureAsync(
					paymentEventId,
					"Matched routing rule has null client.",
					cancellationToken);

				return new RoutingResult
				{
					Status = "FAILED",
					Message = "Matched routing rule has null client.",
					PaymentEventId = paymentEventId,
					RouteId = selectedRoute.Id
				};
			}

			long? endpointId = selectedRoute.TargetClientEndpoint;

			if (!endpointId.HasValue)
			{
				endpointId = await _db.QueryFirstOrDefaultAsync<long?>(
					new CommandDefinition(@"
SELECT TOP 1 id
FROM client_endpoints
WHERE client = @Client
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_enabled, 1) = 1
  AND (
        status IS NULL OR status = '' OR UPPER(status) = 'ACTIVE'
      )
ORDER BY ISNULL(is_primary, 0) DESC, id
", new
					{
						Client = selectedRoute.Client.Value
					}, cancellationToken: cancellationToken));
			}

			if (!endpointId.HasValue)
			{
				await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET client = @Client,
    route_status = 'FAILED',
    status_reason = 'Client matched, but no enabled endpoint was found.',
    updated_at = GETDATE()
WHERE id = @Id
", new
				{
					Id = paymentEventId,
					Client = selectedRoute.Client.Value
				}, cancellationToken: cancellationToken));

				return new RoutingResult
				{
					Status = "FAILED",
					Message = "Client matched, but no enabled endpoint was found.",
					PaymentEventId = paymentEventId,
					Client = selectedRoute.Client.Value
				};
			}

			var routeId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO event_routes (
    payment_event,
    client_endpoint,
    client,
    route_mode,
    route_rule_name,
    route_rule_code,
    route_priority,
    match_details,
    route_status,
    failure_reason,
    is_selected,
    requires_layer_3,
    routing_started_at,
    routed_at,
    created_at,
    description
)
VALUES (
    @PaymentEvent,
    @ClientEndpoint,
    @Client,
    @RouteMode,
    @RouteRuleName,
    @RouteRuleCode,
    @RoutePriority,
    @MatchDetails,
    'SELECTED',
    '',
    1,
    @RequiresLayer3,
    GETDATE(),
    GETDATE(),
    GETDATE(),
    @Description
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					PaymentEvent = paymentEventId,
					ClientEndpoint = endpointId.Value,
					Client = selectedRoute.Client.Value,
					RouteMode = selectedRoute.RequiresLayer3 ? "VIA_L3" : "DIRECT",
					RouteRuleName = selectedRoute.RouteName ?? "ProviderClientRoute",
					RouteRuleCode = selectedRoute.RouteCode ?? "PROVIDER_CLIENT_ROUTE",
					RoutePriority = selectedRoute.Priority ?? 1,
					MatchDetails = BuildMatchDetails(
						paymentEvent,
						selectedRoute,
						effectiveProviderEndpointId,
						accountIdentifier,
						paymentChannelId,
						currencyId),
					RequiresLayer3 = selectedRoute.RequiresLayer3,
					Description = "Route created by routing engine using client_accounts"
				}, cancellationToken: cancellationToken));

			await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET client = @Client,
    route_status = 'MATCHED',
    delivery_status = 'PENDING',
    updated_at = GETDATE()
WHERE id = @Id
", new
			{
				Id = paymentEventId,
				Client = selectedRoute.Client.Value
			}, cancellationToken: cancellationToken));

			return new RoutingResult
			{
				Status = "ROUTED",
				Message = "Payment event routed successfully.",
				PaymentEventId = paymentEventId,
				RouteId = routeId,
				Client = selectedRoute.Client.Value,
				ClientAccount = selectedRoute.ClientAccount,
				EndpointId = endpointId.Value,
				RouteMode = selectedRoute.RequiresLayer3 ? "VIA_L3" : "DIRECT"
			};
		}

		private async Task UpdatePaymentEventRouteFailureAsync(
			long paymentEventId,
			string reason,
			CancellationToken cancellationToken)
		{
			await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET route_status = 'FAILED',
    status_reason = @Reason,
    updated_at = GETDATE()
WHERE id = @Id
", new
			{
				Id = paymentEventId,
				Reason = reason
			}, cancellationToken: cancellationToken));
		}

		private static string BuildMatchDetails(
			PaymentEventRouteContext paymentEvent,
			ProviderClientRouteRow route,
			long? providerEndpointId,
			string? accountIdentifier,
			Guid? paymentChannelId,
			long? currencyId)
		{
			return string.Join("; ", new[]
			{
				$"provider={paymentEvent.Provider}",
				$"provider_endpoint={providerEndpointId}",
				$"client_account={route.ClientAccount}",
				$"accountIdentifier={accountIdentifier}",
				$"payment_channel_id={paymentChannelId}",
				$"currency_id={currencyId}",
				$"event_type={paymentEvent.EventType}",
				$"currency={paymentEvent.Currency}",
				$"amount={paymentEvent.Amount}",
				$"route_id={route.Id}",
				$"default_route={route.DefaultRoute}",
				$"priority={route.Priority}",
				$"requires_layer_3={route.RequiresLayer3}"
			});
		}

		private sealed class PaymentEventRouteContext
		{
			public long Id { get; set; }
			public string? EventId { get; set; }
			public Guid? Provider { get; set; }
			public Guid? Client { get; set; }
			public Guid? ClientAccount { get; set; }
			public string? Channel { get; set; }
			public Guid? PaymentChannel { get; set; }
			public Guid? EventType { get; set; }
			public string? Currency { get; set; }
			public long? CurrencyID { get; set; }
			public decimal? Amount { get; set; }
			public string? Status { get; set; }
			public string? RouteStatus { get; set; }
			public string? DeliveryStatus { get; set; }
			public string? CorrelationId { get; set; }
			public string? TraceId { get; set; }
			public long? ProviderEndpoint { get; set; }
		}

		private sealed class ProviderClientRouteRow
		{
			public long Id { get; set; }
			public Guid? Provider { get; set; }
			public long? ProviderEndpoint { get; set; }
			public Guid? ClientAccount { get; set; }
			public Guid? Client { get; set; }
			public string? RouteName { get; set; }
			public string? RouteCode { get; set; }
			public Guid? PaymentChannels { get; set; }
			public long? CurrencyId { get; set; }
			public Guid? EventType { get; set; }
			public string? Currency { get; set; }
			public decimal? MinimumAmount { get; set; }
			public decimal? MaximumAmount { get; set; }
			public int? Priority { get; set; }
			public bool? DefaultRoute { get; set; }
			public bool RequiresLayer3 { get; set; }
			public long? TargetClientEndpoint { get; set; }
			public string? Status { get; set; }
			public DateTime? EffectiveFrom { get; set; }
			public DateTime? EffectiveTo { get; set; }
			public bool? IsActive { get; set; }
			public bool? IsDeleted { get; set; }
		}
	}
}
