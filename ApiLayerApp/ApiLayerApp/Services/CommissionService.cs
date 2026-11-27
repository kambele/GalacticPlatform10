using System.Data;
using System.Text.Json;
using Dapper;

namespace ApiLayerApp.Services
{
	public sealed class CommissionService : ICommissionService
	{
		private const string TriggerOnDeliverySuccess = "ON_DELIVERY_SUCCESS";

		private readonly IDbConnection _db;
		private readonly ILogger<CommissionService> _logger;

		public CommissionService(
			IDbConnection db,
			ILogger<CommissionService> logger)
		{
			_db = db;
			_logger = logger;
		}

		public async Task<CommissionProcessingResult> ProcessDeliveredPaymentEventAsync(
			long paymentEventId,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default)
		{
			if (_db.State != ConnectionState.Open)
			{
				_db.Open();
			}

			using var tx = _db.BeginTransaction();

			var context = await LoadContextAsync(paymentEventId, eventRouteId, cancellationToken, tx);
			if (context == null)
			{
				return new CommissionProcessingResult
				{
					Success = false,
					Status = "FAILED",
					Message = "Payment event context was not found."
				};
			}

			if (!string.Equals(context.DeliveryStatus, "SUCCESS", StringComparison.OrdinalIgnoreCase) &&
				!string.Equals(context.Status, "DELIVERED", StringComparison.OrdinalIgnoreCase))
			{
				return new CommissionProcessingResult
				{
					Success = true,
					Status = "SKIPPED",
					Message = "Commission run skipped because payment delivery is not yet successful."
				};
			}

			var existingRunId = await _db.QueryFirstOrDefaultAsync<long?>(
				new CommandDefinition(@"
SELECT TOP 1 id
FROM commission_runs
WHERE payment_event = @PaymentEvent
  AND commission_trigger = @CommissionTrigger
  AND ISNULL(is_deleted, 0) = 0
  AND UPPER(ISNULL(run_status, '')) IN ('PROCESSING', 'COMPLETED')
ORDER BY id DESC
", new
				{
					PaymentEvent = paymentEventId,
					CommissionTrigger = TriggerOnDeliverySuccess
				}, transaction: tx, cancellationToken: cancellationToken));

			if (existingRunId.HasValue)
			{
				tx.Commit();

				return new CommissionProcessingResult
				{
					Success = true,
					CommissionRunId = existingRunId,
					Status = "SKIPPED",
					Message = "A commission run already exists for this payment event and trigger."
				};
			}

			var runId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO commission_runs (
    payment_event,
    comission_run_reference,
    event_route,
    delivery_attempt,
    commission_trigger,
    run_status,
    started_at,
    correlation_id,
    trace_id,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @PaymentEvent,
    @Reference,
    @EventRoute,
    @DeliveryAttempt,
    @CommissionTrigger,
    'PROCESSING',
    GETDATE(),
    @CorrelationId,
    @TraceId,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					PaymentEvent = paymentEventId,
					Reference = BuildReference("CMR", paymentEventId),
					EventRoute = context.EventRouteId,
					DeliveryAttempt = deliveryAttemptId,
					CommissionTrigger = TriggerOnDeliverySuccess,
					CorrelationId = context.CorrelationId,
					TraceId = context.TraceId,
					Description = "Commission run created after successful payment delivery."
				}, transaction: tx, cancellationToken: cancellationToken));

			try
			{
				var rules = (await LoadRulesAsync(context, cancellationToken, tx)).ToList();
				if (rules.Count == 0)
				{
					await CompleteRunAsync(runId, "SKIPPED", "No active commission rules matched the payment event.", cancellationToken, tx);
					tx.Commit();

					return new CommissionProcessingResult
					{
						Success = true,
						CommissionRunId = runId,
						Status = "SKIPPED",
						Message = "No active commission rules matched the payment event."
					};
				}

				var ruleIds = rules.Select(x => x.Id).Distinct().ToArray();
				var tiers = (await LoadTiersAsync(ruleIds, cancellationToken, tx))
					.GroupBy(x => x.Commission)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var parties = (await LoadRulePartiesAsync(ruleIds, cancellationToken, tx))
					.GroupBy(x => x.Commission)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var conditions = (await LoadConditionsAsync(ruleIds, cancellationToken, tx))
					.GroupBy(x => x.Commission)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var appliedRules = 0;
				var createdAllocations = 0;

				foreach (var rule in rules)
				{
					var ruleConditions = conditions.GetValueOrDefault(rule.Id) ?? new List<CommissionConditionRow>();
					if (!MatchesConditions(context, ruleConditions))
					{
						continue;
					}

					var ruleTiers = tiers.GetValueOrDefault(rule.Id) ?? new List<CommissionTierRow>();
					var calculation = CalculateCommission(context, rule, ruleTiers);
					if (!calculation.IsApplicable)
					{
						continue;
					}

					var runItemId = await _db.ExecuteScalarAsync<long>(
						new CommandDefinition(@"
INSERT INTO commission_run_items (
    commission_run,
    commission_run_item_reference,
    commission,
    commission_tier,
    payment_event,
    base_amount,
    fixed_amount,
    percentage_rate,
    gross_commission,
    tax_amount,
    net_commission,
    currency,
    rule_snapshot_json,
    status,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @CommissionRun,
    @Reference,
    @Commission,
    @CommissionTier,
    @PaymentEvent,
    @BaseAmount,
    @FixedAmount,
    @PercentageRate,
    @GrossCommission,
    @TaxAmount,
    @NetCommission,
    @Currency,
    @RuleSnapshotJson,
    @Status,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
						{
							CommissionRun = runId,
							Reference = BuildReference("CRI", paymentEventId),
							Commission = rule.Id,
							CommissionTier = calculation.SelectedTier?.Id,
							PaymentEvent = context.PaymentEventId,
							BaseAmount = calculation.BaseAmount,
							FixedAmount = calculation.FixedAmount,
							PercentageRate = calculation.PercentageRate,
							GrossCommission = calculation.GrossCommission,
							TaxAmount = calculation.TaxAmount,
							NetCommission = calculation.NetCommission,
							Currency = calculation.CurrencyId ?? context.CurrencyId,
							RuleSnapshotJson = BuildRuleSnapshotJson(rule, calculation, context),
							Status = rule.RequiresApproval ? "PENDING" : "CALCULATED",
							Description = $"Commission calculated for rule {rule.Code ?? rule.Name ?? rule.Id.ToString()}."
						}, transaction: tx, cancellationToken: cancellationToken));

					var ruleParties = parties.GetValueOrDefault(rule.Id) ?? new List<CommissionRulePartyRow>();
					var allocationRows = BuildAllocations(ruleParties, runItemId, calculation, context);

					foreach (var allocation in allocationRows)
					{
						var allocationId = await _db.ExecuteScalarAsync<long>(
							new CommandDefinition(@"
INSERT INTO commission_allocations (
    commission_allocation_reference,
    commission_run_item,
    party_type,
    party_module,
    party_reference,
    share_type,
    share_value,
    gross_amount,
    tax_amount,
    net_amount,
    settlement_status,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @Reference,
    @CommissionRunItem,
    @PartyType,
    @PartyModule,
    @PartyReference,
    @ShareType,
    @ShareValue,
    @GrossAmount,
    @TaxAmount,
    @NetAmount,
    @SettlementStatus,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", allocation, transaction: tx, cancellationToken: cancellationToken));

						await _db.ExecuteAsync(
							new CommandDefinition(@"
INSERT INTO commission_ledger (
    commission_ledger_reference,
    commission_run_item,
    allocation,
    entry_type,
    amount,
    currency,
    posting_status,
    posted_at,
    reference,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @Reference,
    @CommissionRunItem,
    @Allocation,
    @EntryType,
    @Amount,
    @Currency,
    @PostingStatus,
    GETDATE(),
    @ExternalReference,
    @Description,
    0,
    1,
    GETDATE()
)
", new
							{
								Reference = BuildReference("CLG", paymentEventId),
								CommissionRunItem = runItemId,
								Allocation = allocationId,
								EntryType = "ACCRUAL",
								Amount = allocation.GrossAmount,
								Currency = calculation.CurrencyId ?? context.CurrencyId,
								PostingStatus = "PENDING",
								ExternalReference = allocation.Reference,
								Description = $"Commission ledger accrual for {allocation.PartyType}."
							}, transaction: tx, cancellationToken: cancellationToken));

						createdAllocations++;
					}

					appliedRules++;

					if (rule.StopOnMatch || !rule.AllowCombination)
					{
						break;
					}
				}

				var finalStatus = appliedRules > 0 ? "COMPLETED" : "SKIPPED";
				var finalMessage = appliedRules > 0
					? $"Commission processing completed. Applied {appliedRules} rule(s)."
					: "Commission processing completed without applicable rules.";

				await CompleteRunAsync(runId, finalStatus, finalMessage, cancellationToken, tx);
				tx.Commit();

				_logger.LogInformation(
					"Commission processing completed. PaymentEventId: {PaymentEventId}, CommissionRunId: {CommissionRunId}, AppliedRuleCount: {AppliedRuleCount}, AllocationCount: {AllocationCount}",
					paymentEventId,
					runId,
					appliedRules,
					createdAllocations);

				return new CommissionProcessingResult
				{
					Success = true,
					CommissionRunId = runId,
					Status = finalStatus,
					Message = finalMessage,
					AppliedRuleCount = appliedRules,
					AllocationCount = createdAllocations
				};
			}
			catch (Exception ex)
			{
				await CompleteRunAsync(runId, "FAILED", ex.Message, cancellationToken, tx);
				tx.Commit();

				_logger.LogError(
					ex,
					"Commission processing failed. PaymentEventId: {PaymentEventId}, CommissionRunId: {CommissionRunId}",
					paymentEventId,
					runId);

				return new CommissionProcessingResult
				{
					Success = false,
					CommissionRunId = runId,
					Status = "FAILED",
					Message = ex.Message
				};
			}
		}

		private async Task<PaymentEventCommissionContext?> LoadContextAsync(
			long paymentEventId,
			long? eventRouteId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<PaymentEventCommissionContext>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS PaymentEventId,
    pe.provider AS Provider,
    pe.client AS Client,
    pe.payment_channel AS PaymentChannel,
    pe.event_type AS EventType,
    pe.amount AS Amount,
    pe.currency_id AS CurrencyId,
    pe.status AS Status,
    pe.delivery_status AS DeliveryStatus,
    pe.correlation_id AS CorrelationId,
    pe.trace_id AS TraceId,
    er.id AS EventRouteId,
    er.route_mode AS RouteMode,
    ce.id AS ClientEndpointId,
    ce.endpoint_type AS EndpointType
FROM payment_events pe
LEFT JOIN event_routes er
    ON pe.id = er.payment_event
   AND ISNULL(er.is_selected, 0) = 1
   AND (@EventRouteId IS NULL OR er.id = @EventRouteId)
LEFT JOIN client_endpoints ce
    ON er.client_endpoint = ce.id
WHERE pe.id = @PaymentEventId
", new
				{
					PaymentEventId = paymentEventId,
					EventRouteId = eventRouteId
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<CommissionRuleRow>> LoadRulesAsync(
			PaymentEventCommissionContext context,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<CommissionRuleRow>(
				new CommandDefinition(@"
SELECT
    c.id AS Id,
    c.name AS Name,
    c.code AS Code,
    c.commission_type AS CommissionType,
    c.commission_scope AS CommissionScope,
    c.provider AS Provider,
    c.client AS Client,
    c.payment_channel AS PaymentChannel,
    c.event_type AS EventType,
    c.currency AS Currency,
    c.calculation_basis AS CalculationBasis,
    c.calculation_trigger AS CalculationTrigger,
    c.fixed_amount AS FixedAmount,
    c.percentage_rate AS PercentageRate,
    c.calculation_method AS CalculationMethod,
    c.applies_per AS AppliesPer,
    c.minimum_amount AS MinimumAmount,
    c.source_amount_field AS SourceAmountField,
    c.maximum_amount AS MaximumAmount,
    ISNULL(c.taxable, 0) AS Taxable,
    c.tax_rate AS TaxRate,
    c.priority AS Priority,
    c.rounding_mode AS RoundingMode,
    ISNULL(c.is_default, 0) AS IsDefault,
    ISNULL(c.is_active, 0) AS IsActive,
    c.rounding_scale AS RoundingScale,
    ISNULL(c.stop_on_match, 0) AS StopOnMatch,
    ISNULL(c.allow_combination, 0) AS AllowCombination,
    c.reversal_mode AS ReversalMode,
    ISNULL(c.requires_approval, 0) AS RequiresApproval,
    c.settlement_cycle AS SettlementCycle
FROM commissions c
WHERE ISNULL(c.is_deleted, 0) = 0
  AND ISNULL(c.is_active, 0) = 1
  AND UPPER(ISNULL(c.status, 'ACTIVE')) = 'ACTIVE'
  AND UPPER(ISNULL(c.calculation_trigger, '')) = @CommissionTrigger
  AND (c.provider IS NULL OR c.provider = @Provider)
  AND (c.client IS NULL OR c.client = @Client)
  AND (c.payment_channel IS NULL OR c.payment_channel = @PaymentChannel)
  AND (c.currency IS NULL OR c.currency = @CurrencyId)
  AND (c.event_type IS NULL OR c.event_type = @EventType)
  AND (c.effective_from IS NULL OR c.effective_from <= GETDATE())
  AND (c.effective_to IS NULL OR c.effective_to >= GETDATE())
ORDER BY ISNULL(c.priority, 999999), c.id
", new
				{
					CommissionTrigger = TriggerOnDeliverySuccess,
					context.Provider,
					context.Client,
					context.PaymentChannel,
					context.CurrencyId,
					context.EventType
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<CommissionTierRow>> LoadTiersAsync(
			long[] commissionIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (commissionIds.Length == 0)
			{
				return Array.Empty<CommissionTierRow>();
			}

			return await _db.QueryAsync<CommissionTierRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    commission AS Commission,
    tier_name AS TierName,
    tier_type AS TierType,
    from_amount AS FromAmount,
    currency AS Currency,
    to_amount AS ToAmount,
    fixed_amount AS FixedAmount,
    percentage_rate AS PercentageRate,
    ISNULL(inclusive_from, 1) AS InclusiveFrom,
    minimum_amount AS MinimumAmount,
    maximum_amount AS MaximumAmount,
    ISNULL(inclusive_to, 1) AS InclusiveTo,
    ISNULL(taxable, 0) AS Taxable,
    tax_rate AS TaxRate,
    priority AS Priority,
    ISNULL(is_active, 0) AS IsActive,
    rounding_mode AS RoundingMode,
    rounding_scale AS RoundingScale
FROM commission_tiers
WHERE commission IN @CommissionIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { CommissionIds = commissionIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<CommissionRulePartyRow>> LoadRulePartiesAsync(
			long[] commissionIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (commissionIds.Length == 0)
			{
				return Array.Empty<CommissionRulePartyRow>();
			}

			return await _db.QueryAsync<CommissionRulePartyRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    commission AS Commission,
    party_type AS PartyType,
    party_module AS PartyModule,
    party_reference AS PartyReference,
    share_type AS ShareType,
    share_value AS ShareValue,
    priority AS Priority,
    ISNULL(is_active, 0) AS IsActive
FROM commission_rule_parties
WHERE commission IN @CommissionIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { CommissionIds = commissionIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<CommissionConditionRow>> LoadConditionsAsync(
			long[] commissionIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (commissionIds.Length == 0)
			{
				return Array.Empty<CommissionConditionRow>();
			}

			return await _db.QueryAsync<CommissionConditionRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    commission AS Commission,
    condition_type AS ConditionType,
    condition_name AS ConditionName,
    operator AS [Operator],
    condition_value AS ConditionValue,
    logical_group AS LogicalGroup,
    priority AS Priority,
    ISNULL(is_active, 0) AS IsActive
FROM commission_conditions
WHERE commission IN @CommissionIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { CommissionIds = commissionIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private static bool MatchesConditions(
			PaymentEventCommissionContext context,
			List<CommissionConditionRow> conditions)
		{
			if (conditions.Count == 0)
			{
				return true;
			}

			foreach (var condition in conditions)
			{
				var actual = ResolveConditionValue(context, condition.ConditionType);
				if (!EvaluateCondition(actual, condition.Operator, condition.ConditionValue))
				{
					return false;
				}
			}

			return true;
		}

		private static string? ResolveConditionValue(
			PaymentEventCommissionContext context,
			string? conditionType)
		{
			return (conditionType ?? string.Empty).Trim().ToUpperInvariant() switch
			{
				"PROVIDER" => context.Provider?.ToString(),
				"CLIENT" => context.Client?.ToString(),
				"PAYMENT_CHANNEL" => context.PaymentChannel?.ToString(),
				"EVENT_TYPE" => context.EventType?.ToString(),
				"CURRENCY" => context.CurrencyId?.ToString(),
				"ROUTE_MODE" => context.RouteMode,
				"ENDPOINT_TYPE" => context.EndpointType,
				"CLIENT_ENDPOINT" => context.ClientEndpointId?.ToString(),
				_ => null
			};
		}

		private static bool EvaluateCondition(
			string? actual,
			string? op,
			string? expected)
		{
			var actualValue = (actual ?? string.Empty).Trim();
			var expectedValue = (expected ?? string.Empty).Trim();

			return (op ?? "EQUALS").Trim().ToUpperInvariant() switch
			{
				"EQUALS" => string.Equals(actualValue, expectedValue, StringComparison.OrdinalIgnoreCase),
				"NOT_EQUALS" => !string.Equals(actualValue, expectedValue, StringComparison.OrdinalIgnoreCase),
				"IN" => expectedValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.Any(x => string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"NOT_IN" => expectedValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.All(x => !string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"LIKE" => actualValue.Contains(expectedValue, StringComparison.OrdinalIgnoreCase),
				_ => string.Equals(actualValue, expectedValue, StringComparison.OrdinalIgnoreCase)
			};
		}

		private static CommissionCalculationResult CalculateCommission(
			PaymentEventCommissionContext context,
			CommissionRuleRow rule,
			List<CommissionTierRow> tiers)
		{
			var baseAmount = context.Amount ?? 0m;
			if (baseAmount <= 0m)
			{
				return CommissionCalculationResult.NotApplicable();
			}

			var method = NormalizeUpper(rule.CommissionType, rule.CalculationMethod);
			var eligibleTiers = tiers
				.Where(x => x.Currency == null || x.Currency == context.CurrencyId)
				.ToList();

			var selectedTier = eligibleTiers.FirstOrDefault(x => TierMatches(x, baseAmount));

			if (method == "TIERED" && selectedTier == null)
			{
				return CommissionCalculationResult.NotApplicable();
			}

			var fixedAmount = selectedTier?.FixedAmount ?? rule.FixedAmount ?? 0m;
			var percentageRate = selectedTier?.PercentageRate ?? rule.PercentageRate ?? 0m;
			var minimumAmount = NormalizeApplicabilityBound(selectedTier?.MinimumAmount)
				?? NormalizeApplicabilityBound(rule.MinimumAmount);
			var maximumAmount = NormalizeApplicabilityBound(selectedTier?.MaximumAmount)
				?? NormalizeApplicabilityBound(rule.MaximumAmount);

			if (minimumAmount.HasValue && baseAmount < minimumAmount.Value)
			{
				return CommissionCalculationResult.NotApplicable();
			}

			if (maximumAmount.HasValue && baseAmount > maximumAmount.Value)
			{
				return CommissionCalculationResult.NotApplicable();
			}

			var gross = method switch
			{
				"FIXED" => fixedAmount,
				"PERCENTAGE" => baseAmount * percentageRate,
				"TIERED" => fixedAmount + (baseAmount * percentageRate),
				"HYBRID" => fixedAmount + (baseAmount * percentageRate),
				_ => fixedAmount + (baseAmount * percentageRate)
			};

			var taxable = selectedTier?.Taxable ?? rule.Taxable;
			var taxRate = selectedTier?.TaxRate ?? rule.TaxRate ?? 0m;
			var roundingMode = selectedTier?.RoundingMode ?? rule.RoundingMode;
			var roundingScale = selectedTier?.RoundingScale ?? rule.RoundingScale ?? 2;

			gross = ApplyRounding(gross, roundingMode, roundingScale);
			var tax = taxable ? ApplyRounding(gross * (taxRate / 100m), roundingMode, roundingScale) : 0m;
			var net = ApplyRounding(gross - tax, roundingMode, roundingScale);

			return new CommissionCalculationResult
			{
				IsApplicable = gross > 0m,
				BaseAmount = baseAmount,
				FixedAmount = fixedAmount,
				PercentageRate = percentageRate,
				GrossCommission = gross,
				TaxAmount = tax,
				NetCommission = net,
				CurrencyId = selectedTier?.Currency ?? rule.Currency ?? context.CurrencyId,
				SelectedTier = selectedTier
			};
		}

		private static bool TierMatches(CommissionTierRow tier, decimal amount)
		{
			var lowerPass = !tier.FromAmount.HasValue ||
				(tier.InclusiveFrom ? amount >= tier.FromAmount.Value : amount > tier.FromAmount.Value);

			var upperPass = !tier.ToAmount.HasValue ||
				(tier.InclusiveTo ? amount <= tier.ToAmount.Value : amount < tier.ToAmount.Value);

			return lowerPass && upperPass;
		}

		private static decimal? NormalizeApplicabilityBound(decimal? value)
		{
			if (!value.HasValue || value.Value <= 0m)
			{
				return null;
			}

			return value.Value;
		}

		private static decimal ApplyRounding(decimal value, string? roundingMode, int scale)
		{
			scale = scale < 0 ? 2 : scale;

			return NormalizeUpper(roundingMode) switch
			{
				"UP" => RoundAwayFromZero(value, scale),
				"DOWN" => RoundTowardZero(value, scale),
				"BANKERS" => Math.Round(value, scale, MidpointRounding.ToEven),
				_ => Math.Round(value, scale, MidpointRounding.AwayFromZero)
			};
		}

		private static decimal RoundAwayFromZero(decimal value, int scale)
		{
			var factor = (decimal)Math.Pow(10, scale);
			return value >= 0
				? Math.Ceiling(value * factor) / factor
				: Math.Floor(value * factor) / factor;
		}

		private static decimal RoundTowardZero(decimal value, int scale)
		{
			var factor = (decimal)Math.Pow(10, scale);
			return value >= 0
				? Math.Floor(value * factor) / factor
				: Math.Ceiling(value * factor) / factor;
		}

		private static string BuildRuleSnapshotJson(
			CommissionRuleRow rule,
			CommissionCalculationResult calculation,
			PaymentEventCommissionContext context)
		{
			return JsonSerializer.Serialize(new
			{
				Rule = rule,
				Tier = calculation.SelectedTier,
				Context = new
				{
					context.PaymentEventId,
					context.Provider,
					context.Client,
					context.PaymentChannel,
					context.EventType,
					context.Amount,
					context.CurrencyId,
					context.RouteMode,
					context.EndpointType,
					context.ClientEndpointId
				},
				Calculation = new
				{
					calculation.BaseAmount,
					calculation.FixedAmount,
					calculation.PercentageRate,
					calculation.GrossCommission,
					calculation.TaxAmount,
					calculation.NetCommission
				}
			});
		}

		private static List<AllocationInsertRow> BuildAllocations(
			List<CommissionRulePartyRow> parties,
			long commissionRunItemId,
			CommissionCalculationResult calculation,
			PaymentEventCommissionContext context)
		{
			if (parties.Count == 0)
			{
				return new List<AllocationInsertRow>
				{
					new()
					{
						Reference = BuildReference("CAL", context.PaymentEventId),
						CommissionRunItem = commissionRunItemId,
						PartyType = "PROVIDER",
						PartyModule = "financial_providers",
						PartyReference = context.Provider?.ToString(),
						ShareType = "PERCENTAGE",
						ShareValue = 100m,
						GrossAmount = calculation.GrossCommission,
						TaxAmount = calculation.TaxAmount,
						NetAmount = calculation.NetCommission,
						SettlementStatus = "PENDING",
						Description = "Default provider allocation."
					}
				};
			}

			var allocations = new List<AllocationInsertRow>();
			var remainingGross = calculation.GrossCommission;
			var remainingTax = calculation.TaxAmount;
			var remainingNet = calculation.NetCommission;

			foreach (var party in parties)
			{
				var shareType = NormalizeUpper(party.ShareType);
				var gross = shareType == "FIXED"
					? Math.Min(party.ShareValue ?? 0m, remainingGross)
					: Math.Round(calculation.GrossCommission * ((party.ShareValue ?? 0m) / 100m), 2, MidpointRounding.AwayFromZero);

				var ratio = calculation.GrossCommission <= 0m ? 0m : gross / calculation.GrossCommission;
				var tax = Math.Round(calculation.TaxAmount * ratio, 2, MidpointRounding.AwayFromZero);
				var net = Math.Round(gross - tax, 2, MidpointRounding.AwayFromZero);

				remainingGross -= gross;
				remainingTax -= tax;
				remainingNet -= net;

				allocations.Add(new AllocationInsertRow
				{
					Reference = BuildReference("CAL", context.PaymentEventId),
					CommissionRunItem = commissionRunItemId,
					PartyType = party.PartyType,
					PartyModule = party.PartyModule,
					PartyReference = party.PartyReference,
					ShareType = party.ShareType,
					ShareValue = party.ShareValue,
					GrossAmount = gross,
					TaxAmount = tax,
					NetAmount = net,
					SettlementStatus = "PENDING",
					Description = $"Commission allocation for {party.PartyType}."
				});
			}

			if (allocations.Count > 0)
			{
				allocations[^1].GrossAmount += remainingGross;
				allocations[^1].TaxAmount += remainingTax;
				allocations[^1].NetAmount += remainingNet;
			}

			return allocations;
		}

		private async Task CompleteRunAsync(
			long runId,
			string runStatus,
			string message,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE commission_runs
SET run_status = @RunStatus,
    completed_at = GETDATE(),
    error_message = @ErrorMessage,
    date_updated = GETDATE()
WHERE id = @Id
", new
				{
					Id = runId,
					RunStatus = runStatus,
					ErrorMessage = message
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private static string BuildReference(string prefix, long? key)
		{
			return $"{prefix}-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{key.GetValueOrDefault()}";
		}

		private static string NormalizeUpper(params string?[] values)
		{
			foreach (var value in values)
			{
				if (!string.IsNullOrWhiteSpace(value))
				{
					return value.Trim().ToUpperInvariant();
				}
			}

			return string.Empty;
		}

		private sealed class PaymentEventCommissionContext
		{
			public long PaymentEventId { get; set; }
			public Guid? Provider { get; set; }
			public Guid? Client { get; set; }
			public Guid? PaymentChannel { get; set; }
			public Guid? EventType { get; set; }
			public decimal? Amount { get; set; }
			public long? CurrencyId { get; set; }
			public string? Status { get; set; }
			public string? DeliveryStatus { get; set; }
			public string? CorrelationId { get; set; }
			public string? TraceId { get; set; }
			public long? EventRouteId { get; set; }
			public string? RouteMode { get; set; }
			public long? ClientEndpointId { get; set; }
			public string? EndpointType { get; set; }
		}

		private sealed class CommissionRuleRow
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? CommissionType { get; set; }
			public string? CommissionScope { get; set; }
			public Guid? Provider { get; set; }
			public Guid? Client { get; set; }
			public Guid? PaymentChannel { get; set; }
			public Guid? EventType { get; set; }
			public long? Currency { get; set; }
			public string? CalculationBasis { get; set; }
			public string? CalculationTrigger { get; set; }
			public decimal? FixedAmount { get; set; }
			public decimal? PercentageRate { get; set; }
			public string? CalculationMethod { get; set; }
			public string? AppliesPer { get; set; }
			public decimal? MinimumAmount { get; set; }
			public string? SourceAmountField { get; set; }
			public decimal? MaximumAmount { get; set; }
			public bool Taxable { get; set; }
			public decimal? TaxRate { get; set; }
			public int? Priority { get; set; }
			public string? RoundingMode { get; set; }
			public bool IsDefault { get; set; }
			public bool IsActive { get; set; }
			public int? RoundingScale { get; set; }
			public bool StopOnMatch { get; set; }
			public bool AllowCombination { get; set; }
			public string? ReversalMode { get; set; }
			public bool RequiresApproval { get; set; }
			public string? SettlementCycle { get; set; }
		}

		private sealed class CommissionTierRow
		{
			public long Id { get; set; }
			public long Commission { get; set; }
			public string? TierName { get; set; }
			public string? TierType { get; set; }
			public decimal? FromAmount { get; set; }
			public long? Currency { get; set; }
			public decimal? ToAmount { get; set; }
			public decimal? FixedAmount { get; set; }
			public decimal? PercentageRate { get; set; }
			public bool InclusiveFrom { get; set; }
			public decimal? MinimumAmount { get; set; }
			public decimal? MaximumAmount { get; set; }
			public bool InclusiveTo { get; set; }
			public bool Taxable { get; set; }
			public decimal? TaxRate { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
			public string? RoundingMode { get; set; }
			public int? RoundingScale { get; set; }
		}

		private sealed class CommissionRulePartyRow
		{
			public long Id { get; set; }
			public long Commission { get; set; }
			public string? PartyType { get; set; }
			public string? PartyModule { get; set; }
			public string? PartyReference { get; set; }
			public string? ShareType { get; set; }
			public decimal? ShareValue { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class CommissionConditionRow
		{
			public long Id { get; set; }
			public long Commission { get; set; }
			public string? ConditionType { get; set; }
			public string? ConditionName { get; set; }
			public string? Operator { get; set; }
			public string? ConditionValue { get; set; }
			public string? LogicalGroup { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class CommissionCalculationResult
		{
			public bool IsApplicable { get; set; }
			public decimal BaseAmount { get; set; }
			public decimal FixedAmount { get; set; }
			public decimal PercentageRate { get; set; }
			public decimal GrossCommission { get; set; }
			public decimal TaxAmount { get; set; }
			public decimal NetCommission { get; set; }
			public long? CurrencyId { get; set; }
			public CommissionTierRow? SelectedTier { get; set; }

			public static CommissionCalculationResult NotApplicable() => new()
			{
				IsApplicable = false
			};
		}

		private sealed class AllocationInsertRow
		{
			public string? Reference { get; set; }
			public long CommissionRunItem { get; set; }
			public string? PartyType { get; set; }
			public string? PartyModule { get; set; }
			public string? PartyReference { get; set; }
			public string? ShareType { get; set; }
			public decimal? ShareValue { get; set; }
			public decimal GrossAmount { get; set; }
			public decimal TaxAmount { get; set; }
			public decimal NetAmount { get; set; }
			public string? SettlementStatus { get; set; }
			public string? Description { get; set; }
		}
	}
}
