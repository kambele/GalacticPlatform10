using System.Data;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ApiLayerApp.Models.Config;
using Dapper;
using Microsoft.Extensions.Options;

namespace ApiLayerApp.Services
{
	public sealed class AmlService : IAmlService
	{
		private const string TriggerOnPaymentIngested = "ON_PAYMENT_INGESTED";
		private const string TriggerOnPaymentDelivered = "ON_PAYMENT_DELIVERED";

		private readonly IDbConnection _db;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly ILogger<AmlService> _logger;
		private readonly AmlRegulatoryOptions _regulatoryOptions;

		public AmlService(
			IDbConnection db,
			IHttpClientFactory httpClientFactory,
			ILogger<AmlService> logger,
			IOptions<AmlRegulatoryOptions> regulatoryOptions)
		{
			_db = db;
			_httpClientFactory = httpClientFactory;
			_logger = logger;
			_regulatoryOptions = regulatoryOptions.Value;
		}

		public async Task<AmlProcessingResult> ProcessPaymentEventAsync(
			long paymentEventId,
			string triggerPoint,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default)
		{
			if (_db.State != ConnectionState.Open)
			{
				_db.Open();
			}

			using var tx = _db.BeginTransaction();

			try
			{
				var context = await LoadContextAsync(paymentEventId, eventRouteId, cancellationToken, tx);
				if (context == null)
				{
					tx.Commit();
					return new AmlProcessingResult
					{
						Success = false,
						Status = "FAILED",
						Message = "Payment event context was not found."
					};
				}

				var amlCustomer = await ResolveOrCreateCustomerAsync(context, cancellationToken, tx);
				var watchlists = (await LoadWatchlistsAsync(cancellationToken, tx)).ToList();
				var requestsCreated = 0;
				var matchCount = 0;
				var hasBlockingWatchlistMatch = false;
				var matchSummaries = new List<string>();

				foreach (var watchlist in watchlists)
				{
					var requestId = await CreateScreeningRequestAsync(
						context,
						amlCustomer.Id,
						watchlist,
						triggerPoint,
						cancellationToken,
						tx);

					requestsCreated++;

					var entries = (await LoadWatchlistEntriesAsync(watchlist.Id, cancellationToken, tx)).ToList();
					var matches = FindMatches(context, amlCustomer, watchlist, entries);
					foreach (var match in matches)
					{
						await CreateScreeningMatchAsync(requestId, match, cancellationToken, tx);
						matchCount++;
						matchSummaries.Add($"{watchlist.Code}:{match.MatchStatus}");

						if (watchlist.WatchlistType is "SANCTIONS" or "INTERNAL_BLACKLIST" &&
							string.Equals(match.MatchStatus, "CONFIRMED_MATCH", StringComparison.OrdinalIgnoreCase))
						{
							hasBlockingWatchlistMatch = true;
						}
					}

					await CompleteScreeningRequestAsync(requestId, matches.Count == 0 ? "COMPLETED" : "COMPLETED", cancellationToken, tx);
				}

				var geoRisk = await LoadGeoRiskProfileAsync(amlCustomer.CountryCode, cancellationToken, tx);
				var modelId = await LoadActiveModelIdAsync(
					string.Equals(NormalizeUpper(triggerPoint), TriggerOnPaymentDelivered, StringComparison.Ordinal)
						? "AML-TXN-RISK-V1"
						: "AML-KYC-RISK-V1",
					cancellationToken,
					tx);

				var risk = CalculateRisk(context, amlCustomer, geoRisk, matchCount, hasBlockingWatchlistMatch);
				var riskAssessmentId = await CreateRiskAssessmentAsync(
					context,
					amlCustomer.Id,
					modelId,
					triggerPoint,
					risk,
					cancellationToken,
					tx);

				await UpdateCustomerRiskAsync(amlCustomer.Id, risk, matchCount, hasBlockingWatchlistMatch, cancellationToken, tx);
				await UpdatePaymentEventRiskAsync(context.PaymentEventId, risk, matchSummaries, cancellationToken, tx);

				var rules = (await LoadMonitoringRulesAsync(context, cancellationToken, tx)).ToList();
				var conditions = (await LoadRuleConditionsAsync(rules.Select(x => x.Id).ToArray(), cancellationToken, tx))
					.GroupBy(x => x.AmlMonitoringRule)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var alertCount = 0;
				var caseCount = 0;
				var strReportCount = 0;
				var submissionCount = 0;
				var submittedCount = 0;
				long? strReportId = null;
				long? regulatorySubmissionId = null;
				var shouldBlockProcessing = hasBlockingWatchlistMatch;

				foreach (var rule in rules)
				{
					var ruleConditions = conditions.GetValueOrDefault(rule.Id) ?? new List<AmlRuleConditionRow>();
					if (!await RuleMatchesAsync(context, amlCustomer, risk, geoRisk, rule, ruleConditions, cancellationToken, tx))
					{
						continue;
					}

					var alertId = await EnsureAlertAsync(context, amlCustomer.Id, rule, risk, cancellationToken, tx);
					if (alertId.HasValue)
					{
						alertCount++;
						await CreateAlertActionAsync(alertId.Value, "CREATE", "COMPLETED", null, "OPEN", $"Alert created from AML rule {rule.Code ?? rule.Name}.", cancellationToken, tx);
					}

					if (NormalizeUpper(rule.ActionType) is "BLOCK" or "ESCALATE" ||
						NormalizeUpper(rule.Severity) == "CRITICAL")
					{
						var caseResult = await EnsureCaseAsync(context, amlCustomer.Id, rule, risk, cancellationToken, tx);
						if (caseResult.CaseId.HasValue)
						{
							if (caseResult.Created)
							{
								caseCount++;
								await CreateCaseActionAsync(caseResult.CaseId.Value, "CREATE_CASE", "COMPLETED", null, $"Case created from AML rule {rule.Code ?? rule.Name}.", cancellationToken, tx);
							}

							var compliance = await HandleComplianceEscalationAsync(
								context,
								caseResult,
								rule,
								risk,
								hasBlockingWatchlistMatch,
								cancellationToken,
								tx);

							strReportCount += compliance.StrReportCount;
							submissionCount += compliance.RegulatorySubmissionCount;
							submittedCount += compliance.SubmittedRegulatoryCount;
							strReportId ??= compliance.StrReportId;
							regulatorySubmissionId ??= compliance.RegulatorySubmissionId;
						}
					}

					if (NormalizeUpper(rule.ActionType) == "BLOCK")
					{
						shouldBlockProcessing = true;
					}
				}

				if (hasBlockingWatchlistMatch)
				{
					var sanctionsCase = await EnsureScreeningCaseAsync(context, amlCustomer.Id, risk, cancellationToken, tx);
					if (sanctionsCase.CaseId.HasValue)
					{
						if (sanctionsCase.Created)
						{
							caseCount++;
							await CreateCaseActionAsync(sanctionsCase.CaseId.Value, "CREATE_CASE", "COMPLETED", null, "Case created from confirmed AML screening match.", cancellationToken, tx);
						}

						var compliance = await HandleComplianceEscalationAsync(
							context,
							sanctionsCase,
							null,
							risk,
							true,
							cancellationToken,
							tx);

						strReportCount += compliance.StrReportCount;
						submissionCount += compliance.RegulatorySubmissionCount;
						submittedCount += compliance.SubmittedRegulatoryCount;
						strReportId ??= compliance.StrReportId;
						regulatorySubmissionId ??= compliance.RegulatorySubmissionId;
					}
				}

				if (shouldBlockProcessing && NormalizeUpper(triggerPoint) == TriggerOnPaymentIngested)
				{
					await _db.ExecuteAsync(
						new CommandDefinition(@"
UPDATE payment_events
SET status = 'AML_REVIEW',
    status_reason = @Reason,
    route_status = 'BLOCKED',
    delivery_status = 'PENDING',
    updated_at = GETDATE()
WHERE id = @Id
", new
						{
							Id = context.PaymentEventId,
							Reason = "Payment event held for AML review."
						}, transaction: tx, cancellationToken: cancellationToken));
				}

				tx.Commit();

				var status = shouldBlockProcessing ? "REVIEW" : "COMPLETED";
				var message = shouldBlockProcessing
					? "AML processing completed and the payment event was held for compliance review."
					: "AML processing completed successfully.";

				_logger.LogInformation(
					"AML processing finished. PaymentEventId: {PaymentEventId}, Trigger: {Trigger}, AmlCustomerId: {AmlCustomerId}, RiskScore: {RiskScore}, RiskRating: {RiskRating}, ScreeningRequestCount: {ScreeningRequestCount}, MatchCount: {MatchCount}, AlertCount: {AlertCount}, CaseCount: {CaseCount}, StrReportCount: {StrReportCount}, RegulatorySubmissionCount: {RegulatorySubmissionCount}, SubmittedRegulatoryCount: {SubmittedRegulatoryCount}, ShouldBlock: {ShouldBlock}",
					paymentEventId,
					triggerPoint,
					amlCustomer.Id,
					risk.Score,
					risk.Rating,
					requestsCreated,
					matchCount,
					alertCount,
					caseCount,
					strReportCount,
					submissionCount,
					submittedCount,
					shouldBlockProcessing);

				return new AmlProcessingResult
				{
					Success = true,
					Status = status,
					Message = message,
					AmlCustomerId = amlCustomer.Id,
					RiskAssessmentId = riskAssessmentId,
					RiskScore = risk.Score,
					RiskRating = risk.Rating,
					ScreeningRequestCount = requestsCreated,
					MatchCount = matchCount,
					AlertCount = alertCount,
					CaseCount = caseCount,
					StrReportCount = strReportCount,
					RegulatorySubmissionCount = submissionCount,
					SubmittedRegulatoryCount = submittedCount,
					StrReportId = strReportId,
					RegulatorySubmissionId = regulatorySubmissionId,
					ShouldBlockProcessing = shouldBlockProcessing
				};
			}
			catch (Exception ex)
			{
				tx.Rollback();
				_logger.LogError(ex, "AML processing failed. PaymentEventId: {PaymentEventId}, Trigger: {Trigger}", paymentEventId, triggerPoint);
				return new AmlProcessingResult
				{
					Success = false,
					Status = "FAILED",
					Message = ex.Message
				};
			}
		}

		public async Task<int> SubmitPendingRegulatorySubmissionsAsync(CancellationToken cancellationToken = default)
		{
			if (_db.State != ConnectionState.Open)
			{
				_db.Open();
			}

			using var tx = _db.BeginTransaction();

			try
			{
				var pendingSubmissions = (await LoadPendingRegulatorySubmissionsAsync(cancellationToken, tx)).ToList();
				var processed = 0;

				foreach (var submission in pendingSubmissions)
				{
					var handoff = await SubmitRegulatorySubmissionAsync(submission, cancellationToken, tx);
					if (handoff.Attempted)
					{
						processed++;
					}
				}

				tx.Commit();
				return processed;
			}
			catch
			{
				tx.Rollback();
				throw;
			}
		}

		private async Task<AmlPaymentEventContext?> LoadContextAsync(
			long paymentEventId,
			long? eventRouteId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<AmlPaymentEventContext>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS PaymentEventId,
    pe.event_id AS EventId,
    pe.provider_event_id AS ProviderEventId,
    pe.provider AS Provider,
    pe.client AS Client,
    pe.client_account AS ClientAccount,
    pe.payment_channel AS PaymentChannel,
    pe.event_type AS EventType,
    pet.code AS EventTypeCode,
    pet.name AS EventTypeName,
    pe.amount AS Amount,
    pe.currency_id AS CurrencyId,
    pe.status AS Status,
    pe.route_status AS RouteStatus,
    pe.delivery_status AS DeliveryStatus,
    pe.correlation_id AS CorrelationId,
    pe.trace_id AS TraceId,
    pe.external_reference AS ExternalReference,
    pe.institution_reference AS InstitutionReference,
    pe.narration AS Narration,
    pe.payee_name AS PayeeName,
    pe.payer_name AS PayerName,
    pe.payer_account_masked AS PayerAccountMasked,
    pe.payer_bank_code AS PayerBankCode,
    ca.account_identifier AS AccountIdentifier,
    er.id AS EventRouteId,
    er.route_mode AS RouteMode,
    ce.endpoint_type AS EndpointType
FROM payment_events pe
LEFT JOIN payment_event_types pet
    ON pe.event_type = pet.id
LEFT JOIN client_accounts ca
    ON pe.client_account = ca.id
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

		private async Task<AmlCustomerRow> ResolveOrCreateCustomerAsync(
			AmlPaymentEventContext context,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var customer = await _db.QueryFirstOrDefaultAsync<AmlCustomerRow>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS Id,
    client AS Client,
    client_account AS ClientAccount,
    provider AS Provider,
    customer_reference AS CustomerReference,
    full_name AS FullName,
    customer_type AS CustomerType,
    national_id AS NationalId,
    mobile_number AS MobileNumber,
    email_address AS EmailAddress,
    country_code AS CountryCode,
    risk_rating AS RiskRating,
    kyc_status AS KycStatus,
    screening_status AS ScreeningStatus
FROM aml_customers
WHERE ISNULL(is_deleted, 0) = 0
  AND (
        (client_account IS NOT NULL AND client_account = @ClientAccount)
        OR (
            client = @Client
            AND provider = @Provider
            AND customer_reference = @CustomerReference
        )
      )
ORDER BY id DESC
", new
				{
					context.ClientAccount,
					context.Client,
					context.Provider,
					CustomerReference = context.AccountIdentifier ?? context.EventId
				}, transaction: transaction, cancellationToken: cancellationToken));

			if (customer != null)
			{
				return customer;
			}

			var customerId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_customers (
    client,
    client_account,
    provider,
    customer_reference,
    full_name,
    customer_type,
    national_id,
    mobile_number,
    email_address,
    country_code,
    risk_rating,
    kyc_status,
    screening_status,
    is_active,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @Client,
    @ClientAccount,
    @Provider,
    @CustomerReference,
    @FullName,
    @CustomerType,
    @NationalId,
    @MobileNumber,
    @EmailAddress,
    @CountryCode,
    'MEDIUM',
    'PENDING',
    'NOT_SCREENED',
    1,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					context.Client,
					context.ClientAccount,
					context.Provider,
					CustomerReference = context.AccountIdentifier ?? context.EventId,
					FullName = context.PayeeName ?? context.PayerName ?? context.AccountIdentifier,
					CustomerType = "INDIVIDUAL",
					NationalId = (string?)null,
					MobileNumber = TryExtractMobile(context.AccountIdentifier),
					EmailAddress = (string?)null,
					CountryCode = "NA",
					Description = $"AML customer created from payment event {context.EventId}."
				}, transaction: transaction, cancellationToken: cancellationToken));

			return new AmlCustomerRow
			{
				Id = customerId,
				Client = context.Client,
				ClientAccount = context.ClientAccount,
				Provider = context.Provider,
				CustomerReference = context.AccountIdentifier ?? context.EventId,
				FullName = context.PayeeName ?? context.PayerName ?? context.AccountIdentifier,
				CustomerType = "INDIVIDUAL",
				MobileNumber = TryExtractMobile(context.AccountIdentifier),
				CountryCode = "NA",
				RiskRating = "MEDIUM",
				KycStatus = "PENDING",
				ScreeningStatus = "NOT_SCREENED"
			};
		}

		private async Task<IEnumerable<AmlWatchlistRow>> LoadWatchlistsAsync(
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<AmlWatchlistRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    name AS Name,
    code AS Code,
    watchlist_type AS WatchlistType
FROM aml_watchlists
WHERE ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
  AND UPPER(ISNULL(status, 'ACTIVE')) = 'ACTIVE'
ORDER BY id
", transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<AmlWatchlistEntryRow>> LoadWatchlistEntriesAsync(
			long watchlistId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<AmlWatchlistEntryRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    watchlist AS Watchlist,
    entry_reference AS EntryReference,
    entity_name AS EntityName,
    entity_type AS EntityType,
    primary_identifier AS PrimaryIdentifier,
    country_code AS CountryCode,
    entry_status AS EntryStatus,
    risk_category AS RiskCategory
FROM aml_watchlist_entries
WHERE watchlist = @WatchlistId
  AND ISNULL(is_deleted, 0) = 0
  AND UPPER(ISNULL(entry_status, 'ACTIVE')) = 'ACTIVE'
", new { WatchlistId = watchlistId }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<long> CreateScreeningRequestAsync(
			AmlPaymentEventContext context,
			long amlCustomerId,
			AmlWatchlistRow watchlist,
			string triggerPoint,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_screening_requests (
    aml_customer,
    payment_event,
    request_reference,
    screening_type,
    trigger_source,
    watchlist,
    request_status,
    requested_at,
    correlation_id,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCustomer,
    @PaymentEvent,
    @RequestReference,
    @ScreeningType,
    @TriggerSource,
    @Watchlist,
    'PROCESSING',
    GETDATE(),
    @CorrelationId,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCustomer = amlCustomerId,
					PaymentEvent = context.PaymentEventId,
					RequestReference = BuildReference("ASR", context.PaymentEventId, watchlist.Code),
					ScreeningType = "TRANSACTION",
					TriggerSource = NormalizeUpper(triggerPoint),
					Watchlist = watchlist.Id,
					CorrelationId = context.CorrelationId,
					Description = $"AML screening request for watchlist {watchlist.Code}."
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private List<PendingMatch> FindMatches(
			AmlPaymentEventContext context,
			AmlCustomerRow customer,
			AmlWatchlistRow watchlist,
			List<AmlWatchlistEntryRow> entries)
		{
			var results = new List<PendingMatch>();
			var fullNameCandidates = new[]
			{
				customer.FullName,
				context.PayeeName,
				context.PayerName
			}.Where(x => !string.IsNullOrWhiteSpace(x))
			 .Select(x => x!.Trim())
			 .Distinct(StringComparer.OrdinalIgnoreCase)
			 .ToList();

			var identifierCandidates = new[]
			{
				customer.CustomerReference,
				customer.MobileNumber,
				context.AccountIdentifier,
				context.PayerAccountMasked
			}.Where(x => !string.IsNullOrWhiteSpace(x))
			 .Select(x => x!.Trim())
			 .Distinct(StringComparer.OrdinalIgnoreCase)
			 .ToList();

			foreach (var entry in entries)
			{
				var exactIdentifierMatch = identifierCandidates.Any(x =>
					string.Equals(NormalizeToken(x), NormalizeToken(entry.PrimaryIdentifier), StringComparison.OrdinalIgnoreCase));

				var nameMatch = fullNameCandidates.Any(x =>
					string.Equals(NormalizeToken(x), NormalizeToken(entry.EntityName), StringComparison.OrdinalIgnoreCase));

				if (!exactIdentifierMatch && !nameMatch)
				{
					continue;
				}

				results.Add(new PendingMatch
				{
					WatchlistEntryId = entry.Id,
					MatchReference = BuildReference("ASM", context.PaymentEventId, entry.EntryReference),
					MatchScore = exactIdentifierMatch ? 95m : 72m,
					MatchStatus = exactIdentifierMatch ? "CONFIRMED_MATCH" : "POTENTIAL_MATCH",
					Disposition = "OPEN",
					MatchedName = entry.EntityName,
					MatchedIdentifier = entry.PrimaryIdentifier,
					ConfidenceLevel = exactIdentifierMatch ? "HIGH" : "MEDIUM",
					Description = $"AML match identified against watchlist {watchlist.Code}."
				});
			}

			return results;
		}

		private async Task CreateScreeningMatchAsync(
			long requestId,
			PendingMatch match,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
INSERT INTO aml_screening_matches (
    screening_request,
    watchlist_entry,
    match_reference,
    match_score,
    match_status,
    disposition,
    matched_name,
    matched_identifier,
    confidence_level,
    reviewed_at,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @ScreeningRequest,
    @WatchlistEntry,
    @MatchReference,
    @MatchScore,
    @MatchStatus,
    @Disposition,
    @MatchedName,
    @MatchedIdentifier,
    @ConfidenceLevel,
    NULL,
    @Description,
    0,
    1,
    GETDATE()
)
", new
				{
					ScreeningRequest = requestId,
					WatchlistEntry = match.WatchlistEntryId,
					match.MatchReference,
					match.MatchScore,
					match.MatchStatus,
					match.Disposition,
					match.MatchedName,
					match.MatchedIdentifier,
					match.ConfidenceLevel,
					match.Description
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task CompleteScreeningRequestAsync(
			long requestId,
			string requestStatus,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE aml_screening_requests
SET request_status = @RequestStatus,
    completed_at = GETDATE(),
    date_updated = GETDATE()
WHERE id = @Id
", new { Id = requestId, RequestStatus = requestStatus }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<AmlGeoRiskProfileRow?> LoadGeoRiskProfileAsync(
			string? countryCode,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (string.IsNullOrWhiteSpace(countryCode))
			{
				return null;
			}

			return await _db.QueryFirstOrDefaultAsync<AmlGeoRiskProfileRow>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS Id,
    name AS Name,
    code AS Code,
    country_code AS CountryCode,
    region_name AS RegionName,
    risk_rating AS RiskRating,
    sanction_exposure AS SanctionExposure,
    monitoring_level AS MonitoringLevel
FROM aml_geo_risk_profiles
WHERE country_code = @CountryCode
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
ORDER BY id DESC
", new { CountryCode = countryCode }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<long?> LoadActiveModelIdAsync(
			string code,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<long?>(
				new CommandDefinition(@"
SELECT TOP 1 id
FROM aml_models
WHERE code = @Code
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
ORDER BY id DESC
", new { Code = code }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private static RiskComputation CalculateRisk(
			AmlPaymentEventContext context,
			AmlCustomerRow customer,
			AmlGeoRiskProfileRow? geoRisk,
			int matchCount,
			bool hasBlockingWatchlistMatch)
		{
			var score = 10m;
			var reasons = new List<string>();

			if ((context.Amount ?? 0m) >= 10000m)
			{
				score += 30m;
				reasons.Add("High transaction amount");
			}
			else if ((context.Amount ?? 0m) >= 5000m)
			{
				score += 15m;
				reasons.Add("Elevated transaction amount");
			}

			if (matchCount > 0)
			{
				score += matchCount * 20m;
				reasons.Add("Screening matches detected");
			}

			if (hasBlockingWatchlistMatch)
			{
				score += 30m;
				reasons.Add("Blocking watchlist match");
			}

			var geoRating = NormalizeUpper(geoRisk?.RiskRating);
			if (geoRating == "CRITICAL")
			{
				score += 25m;
				reasons.Add("Critical geography risk");
			}
			else if (geoRating == "HIGH")
			{
				score += 15m;
				reasons.Add("High geography risk");
			}
			else if (geoRating == "MEDIUM")
			{
				score += 5m;
				reasons.Add("Medium geography risk");
			}

			var rating = score switch
			{
				>= 80m => "CRITICAL",
				>= 60m => "HIGH",
				>= 30m => "MEDIUM",
				_ => "LOW"
			};

			return new RiskComputation
			{
				Score = score,
				Rating = rating,
				Reasons = reasons.Count == 0 ? "Baseline AML scoring." : string.Join("; ", reasons)
			};
		}

		private async Task<long> CreateRiskAssessmentAsync(
			AmlPaymentEventContext context,
			long amlCustomerId,
			long? modelId,
			string triggerPoint,
			RiskComputation risk,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_risk_assessments (
    aml_customer,
    assessment_reference,
    assessment_scope,
    risk_score,
    risk_rating,
    scoring_model,
    assessment_status,
    assessed_at,
    assessed_by,
    review_due_at,
    explainability_summary,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCustomer,
    @AssessmentReference,
    @AssessmentScope,
    @RiskScore,
    @RiskRating,
    @ScoringModel,
    'ACTIVE',
    GETDATE(),
    NULL,
    DATEADD(DAY, 30, GETDATE()),
    @ExplainabilitySummary,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCustomer = amlCustomerId,
					AssessmentReference = BuildReference("ARA", context.PaymentEventId, triggerPoint),
					AssessmentScope = NormalizeUpper(triggerPoint) == TriggerOnPaymentIngested ? "TRANSACTION" : "TRANSACTION",
					RiskScore = risk.Score,
					RiskRating = risk.Rating,
					ScoringModel = modelId,
					ExplainabilitySummary = risk.Reasons,
					Description = $"AML risk assessment created from trigger {triggerPoint}."
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task UpdateCustomerRiskAsync(
			long amlCustomerId,
			RiskComputation risk,
			int matchCount,
			bool hasBlockingWatchlistMatch,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE aml_customers
SET risk_rating = @RiskRating,
    kyc_status = CASE WHEN @Blocking = 1 THEN 'IN_REVIEW' ELSE ISNULL(kyc_status, 'PENDING') END,
    screening_status = CASE
        WHEN @Blocking = 1 THEN 'BLOCKED'
        WHEN @MatchCount > 0 THEN 'POTENTIAL_MATCH'
        ELSE 'CLEAR'
    END,
    date_updated = GETDATE()
WHERE id = @Id
", new
				{
					Id = amlCustomerId,
					RiskRating = risk.Rating,
					Blocking = hasBlockingWatchlistMatch,
					MatchCount = matchCount
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task UpdatePaymentEventRiskAsync(
			long paymentEventId,
			RiskComputation risk,
			List<string> matchSummaries,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var flags = matchSummaries.Count == 0
				? $"AML_RISK={risk.Rating}"
				: $"AML_RISK={risk.Rating};MATCHES={string.Join(",", matchSummaries)}";

			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE payment_events
SET risk_score = @RiskScore,
    risk_flags = @RiskFlags,
    updated_at = GETDATE()
WHERE id = @Id
", new
				{
					Id = paymentEventId,
					RiskScore = risk.Score,
					RiskFlags = flags
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<AmlMonitoringRuleRow>> LoadMonitoringRulesAsync(
			AmlPaymentEventContext context,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<AmlMonitoringRuleRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    name AS Name,
    code AS Code,
    rule_type AS RuleType,
    rule_scope AS RuleScope,
    event_type AS EventType,
    payment_channel AS PaymentChannel,
    severity AS Severity,
    priority AS Priority,
    threshold_value AS ThresholdValue,
    threshold_window AS ThresholdWindow,
    action_type AS ActionType,
    status AS Status,
    is_active AS IsActive
FROM aml_monitoring_rules
WHERE ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
  AND UPPER(ISNULL(status, 'ACTIVE')) = 'ACTIVE'
  AND (event_type IS NULL OR event_type = @EventType)
  AND (payment_channel IS NULL OR payment_channel = @PaymentChannel)
ORDER BY ISNULL(priority, 999999), id
", new
				{
					context.EventType,
					context.PaymentChannel
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<AmlRuleConditionRow>> LoadRuleConditionsAsync(
			long[] ruleIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (ruleIds.Length == 0)
			{
				return Array.Empty<AmlRuleConditionRow>();
			}

			return await _db.QueryAsync<AmlRuleConditionRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    aml_monitoring_rule AS AmlMonitoringRule,
    condition_type AS ConditionType,
    operator AS [Operator],
    condition_value AS ConditionValue,
    second_value AS SecondValue,
    logical_group AS LogicalGroup,
    priority AS Priority,
    is_active AS IsActive
FROM aml_rule_conditions
WHERE aml_monitoring_rule IN @RuleIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { RuleIds = ruleIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<bool> RuleMatchesAsync(
			AmlPaymentEventContext context,
			AmlCustomerRow customer,
			RiskComputation risk,
			AmlGeoRiskProfileRow? geoRisk,
			AmlMonitoringRuleRow rule,
			List<AmlRuleConditionRow> conditions,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (!await BaseRuleMatchesAsync(context, geoRisk, rule, cancellationToken, transaction))
			{
				return false;
			}

			foreach (var condition in conditions)
			{
				if (!await ConditionMatchesAsync(context, customer, risk, geoRisk, rule, condition, cancellationToken, transaction))
				{
					return false;
				}
			}

			return true;
		}

		private async Task<bool> BaseRuleMatchesAsync(
			AmlPaymentEventContext context,
			AmlGeoRiskProfileRow? geoRisk,
			AmlMonitoringRuleRow rule,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var amount = context.Amount ?? 0m;
			var threshold = rule.ThresholdValue ?? 0m;
			var normalizedType = NormalizeUpper(rule.RuleType);

			switch (normalizedType)
			{
				case "THRESHOLD":
					return threshold > 0m && amount >= threshold;
				case "VELOCITY":
					var recentCount = await CountRecentTransactionsAsync(context, rule.ThresholdWindow, cancellationToken, transaction);
					return threshold > 0m && recentCount >= threshold;
				case "GEO_RISK":
					return NormalizeUpper(geoRisk?.MonitoringLevel) is "STRICT" or "BLOCKED";
				case "PATTERN":
					var patternCount = await CountRecentTransactionsAsync(context, rule.ThresholdWindow, cancellationToken, transaction);
					return threshold > 0m && patternCount >= threshold;
				case "BEHAVIOURAL":
					return amount > 0m && amount >= threshold;
				case "LINK_ANALYSIS":
					return false;
				default:
					return false;
			}
		}

		private async Task<decimal> CountRecentTransactionsAsync(
			AmlPaymentEventContext context,
			string? thresholdWindow,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var fromDate = ResolveWindowStart(thresholdWindow);

			return await _db.ExecuteScalarAsync<int>(
				new CommandDefinition(@"
SELECT COUNT(1)
FROM payment_events
WHERE client_account = @ClientAccount
  AND ISNULL(is_deleted, 0) = 0
  AND created_at >= @FromDate
", new
				{
					context.ClientAccount,
					FromDate = fromDate
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private static DateTime ResolveWindowStart(string? thresholdWindow)
		{
			return NormalizeUpper(thresholdWindow) switch
			{
				"1_HOUR" => DateTime.UtcNow.AddHours(-1),
				"24_HOURS" => DateTime.UtcNow.AddHours(-24),
				"7_DAYS" => DateTime.UtcNow.AddDays(-7),
				"30_DAYS" => DateTime.UtcNow.AddDays(-30),
				_ => DateTime.UtcNow.AddMinutes(-5)
			};
		}

		private async Task<bool> ConditionMatchesAsync(
			AmlPaymentEventContext context,
			AmlCustomerRow customer,
			RiskComputation risk,
			AmlGeoRiskProfileRow? geoRisk,
			AmlMonitoringRuleRow rule,
			AmlRuleConditionRow condition,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var type = NormalizeUpper(condition.ConditionType);
			return type switch
			{
				"AMOUNT" => CompareDecimal(context.Amount, condition.Operator, condition.ConditionValue, condition.SecondValue),
				"COUNT" => CompareDecimal(await CountRecentTransactionsAsync(context, rule.ThresholdWindow, cancellationToken, transaction), condition.Operator, condition.ConditionValue, condition.SecondValue),
				"COUNTRY" => CompareString(customer.CountryCode ?? geoRisk?.CountryCode, condition.Operator, condition.ConditionValue),
				"CUSTOMER_TYPE" => CompareString(customer.CustomerType, condition.Operator, condition.ConditionValue),
				"RISK_RATING" => CompareString(risk.Rating, condition.Operator, condition.ConditionValue),
				"CHANNEL" => CompareString(context.PaymentChannel?.ToString(), condition.Operator, condition.ConditionValue),
				"EVENT_TYPE" => CompareString(context.EventTypeCode ?? context.EventType?.ToString(), condition.Operator, condition.ConditionValue),
				"TIME_OF_DAY" => CompareDecimal(DateTime.UtcNow.Hour, condition.Operator, condition.ConditionValue, condition.SecondValue),
				_ => true
			};
		}

		private async Task<long?> EnsureAlertAsync(
			AmlPaymentEventContext context,
			long amlCustomerId,
			AmlMonitoringRuleRow rule,
			RiskComputation risk,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var existingId = await _db.QueryFirstOrDefaultAsync<long?>(
				new CommandDefinition(@"
SELECT TOP 1 id
FROM aml_alerts
WHERE payment_event = @PaymentEvent
  AND monitoring_rule = @MonitoringRule
  AND ISNULL(is_deleted, 0) = 0
  AND UPPER(ISNULL(alert_status, 'OPEN')) IN ('OPEN', 'ASSIGNED', 'IN_REVIEW', 'ESCALATED')
ORDER BY id DESC
", new
				{
					PaymentEvent = context.PaymentEventId,
					MonitoringRule = rule.Id
				}, transaction: transaction, cancellationToken: cancellationToken));

			if (existingId.HasValue)
			{
				return null;
			}

			return await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_alerts (
    aml_customer,
    payment_event,
    monitoring_rule,
    screening_match,
    alert_reference,
    alert_type,
    severity,
    alert_status,
    assigned_to,
    raised_at,
    due_at,
    description,
    remarks,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCustomer,
    @PaymentEvent,
    @MonitoringRule,
    NULL,
    @AlertReference,
    @AlertType,
    @Severity,
    'OPEN',
    NULL,
    GETDATE(),
    @DueAt,
    @Description,
    @Remarks,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCustomer = amlCustomerId,
					PaymentEvent = context.PaymentEventId,
					MonitoringRule = rule.Id,
					AlertReference = BuildReference("AAL", context.PaymentEventId, rule.Code),
					AlertType = "TRANSACTION_MONITORING",
					Severity = rule.Severity ?? risk.Rating,
					DueAt = ResolveAlertDueDate(rule.Severity),
					Description = $"AML alert created from monitoring rule {rule.Code ?? rule.Name}.",
					Remarks = $"Risk={risk.Rating}; Score={risk.Score:0.##}"
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task CreateAlertActionAsync(
			long alertId,
			string actionType,
			string actionStatus,
			string? previousStatus,
			string? newStatus,
			string notes,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
INSERT INTO aml_alert_actions (
    aml_alert,
    action_type,
    action_status,
    action_by,
    action_at,
    previous_status,
    new_status,
    action_notes,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlAlert,
    @ActionType,
    @ActionStatus,
    NULL,
    GETDATE(),
    @PreviousStatus,
    @NewStatus,
    @ActionNotes,
    @Description,
    0,
    1,
    GETDATE()
)
", new
				{
					AmlAlert = alertId,
					ActionType = actionType,
					ActionStatus = actionStatus,
					PreviousStatus = previousStatus,
					NewStatus = newStatus,
					ActionNotes = notes,
					Description = notes
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<CaseWorkflowResult> EnsureCaseAsync(
			AmlPaymentEventContext context,
			long amlCustomerId,
			AmlMonitoringRuleRow rule,
			RiskComputation risk,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var existingCase = await _db.QueryFirstOrDefaultAsync<CaseWorkflowResult>(
				new CommandDefinition(@"
SELECT TOP 1 id
    AS CaseId,
    case_reference AS CaseReference,
    ISNULL(str_required, 0) AS StrRequired
FROM aml_cases
WHERE aml_customer = @AmlCustomer
  AND UPPER(ISNULL(case_status, 'OPEN')) IN ('OPEN', 'IN_REVIEW', 'ESCALATED', 'PENDING_APPROVAL')
  AND ISNULL(is_deleted, 0) = 0
ORDER BY id DESC
", new { AmlCustomer = amlCustomerId }, transaction: transaction, cancellationToken: cancellationToken));

			if (existingCase?.CaseId > 0)
			{
				existingCase.Created = false;
				return existingCase;
			}

			var caseReference = BuildReference("ACS", context.PaymentEventId, rule.Code);
			var strRequired = NormalizeUpper(rule.Severity) == "CRITICAL" || NormalizeUpper(rule.ActionType) == "BLOCK";

			var createdId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_cases (
    aml_customer,
    case_reference,
    case_type,
    case_status,
    priority,
    risk_rating,
    assigned_team,
    owner,
    opened_at,
    closed_at,
    str_required,
    description,
    remarks,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCustomer,
    @CaseReference,
    @CaseType,
    @CaseStatus,
    @Priority,
    @RiskRating,
    @AssignedTeam,
    NULL,
    GETDATE(),
    NULL,
    @StrRequired,
    @Description,
    @Remarks,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCustomer = amlCustomerId,
					CaseReference = caseReference,
					CaseType = "TRANSACTION_MONITORING",
					CaseStatus = NormalizeUpper(rule.ActionType) == "BLOCK" ? "PENDING_APPROVAL" : "OPEN",
					Priority = rule.Severity ?? risk.Rating,
					RiskRating = risk.Rating,
					AssignedTeam = NormalizeUpper(rule.Severity) == "CRITICAL" ? "COMPLIANCE" : "L2",
					StrRequired = strRequired,
					Description = $"AML case opened from monitoring rule {rule.Code ?? rule.Name}.",
					Remarks = $"PaymentEventId={context.PaymentEventId}; Risk={risk.Rating}; Score={risk.Score:0.##}"
				}, transaction: transaction, cancellationToken: cancellationToken));

			return new CaseWorkflowResult
			{
				CaseId = createdId,
				CaseReference = caseReference,
				StrRequired = strRequired,
				Created = true
			};
		}

		private async Task<CaseWorkflowResult> EnsureScreeningCaseAsync(
			AmlPaymentEventContext context,
			long amlCustomerId,
			RiskComputation risk,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var existingCase = await _db.QueryFirstOrDefaultAsync<CaseWorkflowResult>(
				new CommandDefinition(@"
SELECT TOP 1 id
    AS CaseId,
    case_reference AS CaseReference,
    ISNULL(str_required, 0) AS StrRequired
FROM aml_cases
WHERE aml_customer = @AmlCustomer
  AND UPPER(ISNULL(case_type, '')) = 'SCREENING_MATCH'
  AND UPPER(ISNULL(case_status, 'OPEN')) IN ('OPEN', 'IN_REVIEW', 'ESCALATED', 'PENDING_APPROVAL')
  AND ISNULL(is_deleted, 0) = 0
ORDER BY id DESC
", new { AmlCustomer = amlCustomerId }, transaction: transaction, cancellationToken: cancellationToken));

			if (existingCase?.CaseId > 0)
			{
				existingCase.Created = false;
				return existingCase;
			}

			var caseReference = BuildReference("ACS", context.PaymentEventId, "SCREEN");
			var createdId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_cases (
    aml_customer,
    case_reference,
    case_type,
    case_status,
    priority,
    risk_rating,
    assigned_team,
    owner,
    opened_at,
    closed_at,
    str_required,
    description,
    remarks,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCustomer,
    @CaseReference,
    'SCREENING_MATCH',
    'PENDING_APPROVAL',
    'CRITICAL',
    @RiskRating,
    'COMPLIANCE',
    NULL,
    GETDATE(),
    NULL,
    1,
    @Description,
    @Remarks,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCustomer = amlCustomerId,
					CaseReference = caseReference,
					RiskRating = risk.Rating,
					Description = "AML case opened from confirmed screening match.",
					Remarks = $"PaymentEventId={context.PaymentEventId}; Risk={risk.Rating}; Score={risk.Score:0.##}"
				}, transaction: transaction, cancellationToken: cancellationToken));

			return new CaseWorkflowResult
			{
				CaseId = createdId,
				CaseReference = caseReference,
				StrRequired = true,
				Created = true
			};
		}

		private async Task<ComplianceFlowResult> HandleComplianceEscalationAsync(
			AmlPaymentEventContext context,
			CaseWorkflowResult caseResult,
			AmlMonitoringRuleRow? rule,
			RiskComputation risk,
			bool hasBlockingWatchlistMatch,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (!caseResult.CaseId.HasValue)
			{
				return ComplianceFlowResult.Empty;
			}

			var requiresStr = caseResult.StrRequired
				|| hasBlockingWatchlistMatch
				|| NormalizeUpper(rule?.Severity) == "CRITICAL"
				|| NormalizeUpper(rule?.ActionType) == "BLOCK";

			if (!_regulatoryOptions.AutoPrepareStr || !requiresStr)
			{
				return ComplianceFlowResult.Empty;
			}

			var strResult = await EnsureStrReportAsync(
				context,
				caseResult.CaseId.Value,
				rule,
				risk,
				cancellationToken,
				transaction);

			if (strResult.Created)
			{
				await CreateCaseActionAsync(caseResult.CaseId.Value, "PREPARE_STR", "COMPLETED", null, $"STR prepared with reference {strResult.StrReference}.", cancellationToken, transaction);
			}

			var submissionResult = await EnsureRegulatorySubmissionAsync(
				strResult.StrReportId,
				strResult.StrReference,
				cancellationToken,
				transaction);

			var handoff = await SubmitRegulatorySubmissionAsync(submissionResult, cancellationToken, transaction);

			return new ComplianceFlowResult
			{
				StrReportCount = strResult.Created ? 1 : 0,
				RegulatorySubmissionCount = submissionResult.Created ? 1 : 0,
				SubmittedRegulatoryCount = handoff.Submitted ? 1 : 0,
				StrReportId = strResult.StrReportId,
				RegulatorySubmissionId = submissionResult.RegulatorySubmissionId
			};
		}

		private async Task<StrWorkflowResult> EnsureStrReportAsync(
			AmlPaymentEventContext context,
			long caseId,
			AmlMonitoringRuleRow? rule,
			RiskComputation risk,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var existing = await _db.QueryFirstOrDefaultAsync<StrWorkflowResult>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS StrReportId,
    str_reference AS StrReference,
    CAST(0 AS bit) AS Created
FROM aml_str_reports
WHERE aml_case = @AmlCase
  AND ISNULL(is_deleted, 0) = 0
ORDER BY id DESC
", new { AmlCase = caseId }, transaction: transaction, cancellationToken: cancellationToken));

			if (existing?.StrReportId > 0)
			{
				return existing;
			}

			var strReference = BuildReference("STR", context.PaymentEventId, rule?.Code ?? "AUTO");
			var strReportId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_str_reports (
    aml_case,
    str_reference,
    report_type,
    reporting_status,
    submission_channel,
    prepared_by,
    prepared_at,
    submitted_at,
    approved_by,
    regulator_reference,
    description,
    remarks,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCase,
    @StrReference,
    'SUSPICIOUS_TRANSACTION_REPORT',
    'READY_FOR_SUBMISSION',
    @SubmissionChannel,
    NULL,
    GETDATE(),
    NULL,
    NULL,
    NULL,
    @Description,
    @Remarks,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlCase = caseId,
					StrReference = strReference,
					SubmissionChannel = _regulatoryOptions.RegulatorName,
					Description = $"STR prepared for AML case {caseId}.",
					Remarks = $"PaymentEventId={context.PaymentEventId}; Risk={risk.Rating}; Score={risk.Score:0.##}; Trigger={rule?.Code ?? "SCREENING"}"
				}, transaction: transaction, cancellationToken: cancellationToken));

			return new StrWorkflowResult
			{
				StrReportId = strReportId,
				StrReference = strReference,
				Created = true
			};
		}

		private async Task<RegulatorySubmissionWorkflowResult> EnsureRegulatorySubmissionAsync(
			long strReportId,
			string strReference,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var existing = await _db.QueryFirstOrDefaultAsync<RegulatorySubmissionWorkflowResult>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS RegulatorySubmissionId,
    submission_reference AS SubmissionReference,
    submission_status AS SubmissionStatus,
    CAST(0 AS bit) AS Created
FROM aml_regulatory_submissions
WHERE aml_str_report = @StrReport
  AND ISNULL(is_deleted, 0) = 0
ORDER BY id DESC
", new { StrReport = strReportId }, transaction: transaction, cancellationToken: cancellationToken));

			if (existing?.RegulatorySubmissionId > 0)
			{
				return existing;
			}

			var submissionReference = BuildReference("ARS", strReportId, _regulatoryOptions.RegulatorName);
			var regulatorySubmissionId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO aml_regulatory_submissions (
    aml_str_report,
    submission_reference,
    regulator_name,
    submission_type,
    submission_status,
    transport_mode,
    correlation_id,
    submitted_at,
    acknowledged_at,
    response_message,
    description,
    remarks,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlStrReport,
    @SubmissionReference,
    @RegulatorName,
    @SubmissionType,
    'PENDING_HANDOFF',
    @TransportMode,
    NULL,
    NULL,
    NULL,
    NULL,
    @Description,
    @Remarks,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					AmlStrReport = strReportId,
					SubmissionReference = submissionReference,
					RegulatorName = _regulatoryOptions.RegulatorName,
					SubmissionType = _regulatoryOptions.SubmissionType,
					TransportMode = _regulatoryOptions.TransportMode,
					Description = $"Regulatory submission prepared for STR {strReference}.",
					Remarks = $"Submission queued for {_regulatoryOptions.RegulatorName}."
				}, transaction: transaction, cancellationToken: cancellationToken));

			return new RegulatorySubmissionWorkflowResult
			{
				RegulatorySubmissionId = regulatorySubmissionId,
				SubmissionReference = submissionReference,
				SubmissionStatus = "PENDING_HANDOFF",
				Created = true
			};
		}

		private async Task<IEnumerable<PendingRegulatorySubmissionRow>> LoadPendingRegulatorySubmissionsAsync(
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<PendingRegulatorySubmissionRow>(
				new CommandDefinition(@"
SELECT
    ars.id AS RegulatorySubmissionId,
    ars.aml_str_report AS AmlStrReport,
    ars.submission_reference AS SubmissionReference,
    ars.regulator_name AS RegulatorName,
    ars.submission_type AS SubmissionType,
    ars.submission_status AS SubmissionStatus,
    ars.transport_mode AS TransportMode,
    asr.str_reference AS StrReference,
    ac.case_reference AS CaseReference,
    ac.risk_rating AS RiskRating,
    ac.priority AS CasePriority,
    ac.description AS CaseDescription
FROM aml_regulatory_submissions ars
INNER JOIN aml_str_reports asr
    ON ars.aml_str_report = asr.id
INNER JOIN aml_cases ac
    ON asr.aml_case = ac.id
WHERE ISNULL(ars.is_deleted, 0) = 0
  AND UPPER(ISNULL(ars.submission_status, 'PENDING_HANDOFF')) IN ('PENDING_HANDOFF', 'FAILED', 'READY_TO_SUBMIT')
ORDER BY ars.id
", transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<SubmissionAttemptResult> SubmitRegulatorySubmissionAsync(
			RegulatorySubmissionWorkflowResult submission,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var pending = await LoadPendingRegulatorySubmissionAsync(submission.RegulatorySubmissionId, cancellationToken, transaction);
			if (pending == null)
			{
				return SubmissionAttemptResult.NotAttempted;
			}

			return await SubmitRegulatorySubmissionAsync(pending, cancellationToken, transaction);
		}

		private async Task<SubmissionAttemptResult> SubmitRegulatorySubmissionAsync(
			PendingRegulatorySubmissionRow submission,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (!_regulatoryOptions.AutoSubmitStrToGoAml)
			{
				return SubmissionAttemptResult.NotAttempted;
			}

			if (string.IsNullOrWhiteSpace(_regulatoryOptions.BaseUrl))
			{
				await MarkRegulatorySubmissionStatusAsync(
					submission.RegulatorySubmissionId,
					"PENDING_HANDOFF",
					"goAML base URL is not configured.",
					null,
					cancellationToken,
					transaction);

				return SubmissionAttemptResult.AttemptedPending;
			}

			var payload = BuildGoAmlPayload(submission);
			var client = _httpClientFactory.CreateClient("goaml");
			client.Timeout = TimeSpan.FromSeconds(Math.Max(5, _regulatoryOptions.TimeoutSeconds));

			var request = new HttpRequestMessage(
				HttpMethod.Post,
				new Uri(new Uri(_regulatoryOptions.BaseUrl!.TrimEnd('/') + "/"), _regulatoryOptions.SubmitPath.TrimStart('/')))
			{
				Content = new StringContent(payload, Encoding.UTF8, "application/json")
			};

			await ApplyGoAmlAuthenticationAsync(request, cancellationToken, transaction);

			try
			{
				var response = await client.SendAsync(request, cancellationToken);
				var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

				if (response.IsSuccessStatusCode)
				{
					await MarkRegulatorySubmissionStatusAsync(
						submission.RegulatorySubmissionId,
						"SUBMITTED",
						Truncate(responseBody, 2000),
						DateTime.UtcNow,
						cancellationToken,
						transaction);

					await UpdateStrReportStatusAsync(submission.AmlStrReport, "SUBMITTED", DateTime.UtcNow, cancellationToken, transaction);
					await UpdateCaseStatusByStrReportAsync(submission.AmlStrReport, "REPORTED", cancellationToken, transaction);
					return SubmissionAttemptResult.AttemptedSubmitted;
				}

				await MarkRegulatorySubmissionStatusAsync(
					submission.RegulatorySubmissionId,
					"FAILED",
					Truncate(responseBody, 2000),
					null,
					cancellationToken,
					transaction);

				await UpdateStrReportStatusAsync(submission.AmlStrReport, "SUBMISSION_FAILED", null, cancellationToken, transaction);
				return SubmissionAttemptResult.AttemptedFailed;
			}
			catch (Exception ex)
			{
				await MarkRegulatorySubmissionStatusAsync(
					submission.RegulatorySubmissionId,
					"FAILED",
					Truncate(ex.Message, 2000),
					null,
					cancellationToken,
					transaction);

				await UpdateStrReportStatusAsync(submission.AmlStrReport, "SUBMISSION_FAILED", null, cancellationToken, transaction);
				return SubmissionAttemptResult.AttemptedFailed;
			}
		}

		private async Task CreateCaseActionAsync(
			long caseId,
			string actionType,
			string actionStatus,
			DateTime? dueAt,
			string notes,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
INSERT INTO aml_case_actions (
    aml_case,
    action_type,
    action_status,
    action_by,
    action_at,
    due_at,
    action_notes,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @AmlCase,
    @ActionType,
    @ActionStatus,
    NULL,
    GETDATE(),
    @DueAt,
    @ActionNotes,
    @Description,
    0,
    1,
    GETDATE()
)
", new
				{
					AmlCase = caseId,
					ActionType = actionType,
					ActionStatus = actionStatus,
					DueAt = dueAt,
					ActionNotes = notes,
					Description = notes
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<PendingRegulatorySubmissionRow?> LoadPendingRegulatorySubmissionAsync(
			long regulatorySubmissionId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<PendingRegulatorySubmissionRow>(
				new CommandDefinition(@"
SELECT
    ars.id AS RegulatorySubmissionId,
    ars.aml_str_report AS AmlStrReport,
    ars.submission_reference AS SubmissionReference,
    ars.regulator_name AS RegulatorName,
    ars.submission_type AS SubmissionType,
    ars.submission_status AS SubmissionStatus,
    ars.transport_mode AS TransportMode,
    asr.str_reference AS StrReference,
    ac.case_reference AS CaseReference,
    ac.risk_rating AS RiskRating,
    ac.priority AS CasePriority,
    ac.description AS CaseDescription
FROM aml_regulatory_submissions ars
INNER JOIN aml_str_reports asr
    ON ars.aml_str_report = asr.id
INNER JOIN aml_cases ac
    ON asr.aml_case = ac.id
WHERE ars.id = @Id
  AND ISNULL(ars.is_deleted, 0) = 0
", new { Id = regulatorySubmissionId }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private string BuildGoAmlPayload(PendingRegulatorySubmissionRow submission)
		{
			return JsonSerializer.Serialize(new
			{
				submissionReference = submission.SubmissionReference,
				regulatorName = submission.RegulatorName ?? _regulatoryOptions.RegulatorName,
				submissionType = submission.SubmissionType ?? _regulatoryOptions.SubmissionType,
				strReference = submission.StrReference,
				caseReference = submission.CaseReference,
				riskRating = submission.RiskRating,
				priority = submission.CasePriority,
				description = submission.CaseDescription,
				submittedAtUtc = DateTime.UtcNow
			});
		}

		private async Task ApplyGoAmlAuthenticationAsync(
			HttpRequestMessage request,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var authType = NormalizeUpper(_regulatoryOptions.AuthType);
			if (authType is "" or "NONE")
			{
				return;
			}

			KeyVaultItemRow? credential = null;
			if (_regulatoryOptions.KeyVaultItemId.HasValue)
			{
				credential = await LoadKeyVaultItemAsync(_regulatoryOptions.KeyVaultItemId.Value, cancellationToken, transaction);
			}

			if (authType == "API_KEY" && !string.IsNullOrWhiteSpace(credential?.SecretReference))
			{
				request.Headers.TryAddWithoutValidation(_regulatoryOptions.ApiKeyHeaderName, credential.SecretReference);
				return;
			}

			if (authType == "BEARER" && !string.IsNullOrWhiteSpace(credential?.SecretReference))
			{
				request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", credential.SecretReference);
				return;
			}

			if (authType == "BASIC" && credential != null &&
				(!string.IsNullOrWhiteSpace(credential.Username) || !string.IsNullOrWhiteSpace(credential.Password)))
			{
				var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{credential.Username}:{credential.Password}"));
				request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
			}
		}

		private async Task<KeyVaultItemRow?> LoadKeyVaultItemAsync(
			long keyVaultItemId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<KeyVaultItemRow>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS Id,
    secret_reference AS SecretReference,
    username AS Username,
    password AS Password
FROM key_vault_items
WHERE id = @Id
", new { Id = keyVaultItemId }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task MarkRegulatorySubmissionStatusAsync(
			long regulatorySubmissionId,
			string submissionStatus,
			string? responseMessage,
			DateTime? submittedAtUtc,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE aml_regulatory_submissions
SET submission_status = @SubmissionStatus,
    submitted_at = CASE WHEN @SubmittedAtUtc IS NULL THEN submitted_at ELSE @SubmittedAtUtc END,
    acknowledged_at = CASE WHEN @SubmissionStatus = 'SUBMITTED' THEN GETDATE() ELSE acknowledged_at END,
    response_message = @ResponseMessage,
    date_updated = GETDATE()
WHERE id = @Id
", new
				{
					Id = regulatorySubmissionId,
					SubmissionStatus = submissionStatus,
					SubmittedAtUtc = submittedAtUtc,
					ResponseMessage = responseMessage
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task UpdateStrReportStatusAsync(
			long strReportId,
			string reportingStatus,
			DateTime? submittedAtUtc,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE aml_str_reports
SET reporting_status = @ReportingStatus,
    submitted_at = CASE WHEN @SubmittedAtUtc IS NULL THEN submitted_at ELSE @SubmittedAtUtc END,
    date_updated = GETDATE()
WHERE id = @Id
", new
				{
					Id = strReportId,
					ReportingStatus = reportingStatus,
					SubmittedAtUtc = submittedAtUtc
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task UpdateCaseStatusByStrReportAsync(
			long strReportId,
			string caseStatus,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE ac
SET ac.case_status = @CaseStatus,
    ac.date_updated = GETDATE()
FROM aml_cases ac
INNER JOIN aml_str_reports asr
    ON ac.id = asr.aml_case
WHERE asr.id = @StrReportId
", new
				{
					StrReportId = strReportId,
					CaseStatus = caseStatus
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private static DateTime ResolveAlertDueDate(string? severity)
		{
			return NormalizeUpper(severity) switch
			{
				"CRITICAL" => DateTime.UtcNow.AddHours(2),
				"HIGH" => DateTime.UtcNow.AddHours(8),
				"MEDIUM" => DateTime.UtcNow.AddDays(1),
				_ => DateTime.UtcNow.AddDays(2)
			};
		}

		private static string? Truncate(string? value, int maxLength)
		{
			if (string.IsNullOrWhiteSpace(value) || value.Length <= maxLength)
			{
				return value;
			}

			return value[..maxLength];
		}

		private static string? TryExtractMobile(string? accountIdentifier)
		{
			if (string.IsNullOrWhiteSpace(accountIdentifier))
			{
				return null;
			}

			var digits = new string(accountIdentifier.Where(char.IsDigit).ToArray());
			return digits.Length >= 7 ? digits : null;
		}

		private static string NormalizeToken(string? value)
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return string.Empty;
			}

			return new string(value
				.Where(char.IsLetterOrDigit)
				.Select(char.ToUpperInvariant)
				.ToArray());
		}

		private static bool CompareString(string? actual, string? op, string? expected)
		{
			var actualValue = (actual ?? string.Empty).Trim();
			var expectedValue = (expected ?? string.Empty).Trim();

			return NormalizeUpper(op) switch
			{
				"NOT_EQUALS" => !string.Equals(actualValue, expectedValue, StringComparison.OrdinalIgnoreCase),
				"IN" => expectedValue.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.Any(x => string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"NOT_IN" => expectedValue.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.All(x => !string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"LIKE" => actualValue.Contains(expectedValue, StringComparison.OrdinalIgnoreCase),
				_ => string.Equals(actualValue, expectedValue, StringComparison.OrdinalIgnoreCase)
			};
		}

		private static bool CompareDecimal(decimal? actual, string? op, string? expected, string? second)
		{
			var actualValue = actual ?? 0m;
			var left = decimal.TryParse(expected, out var parsedLeft) ? parsedLeft : 0m;
			var right = decimal.TryParse(second, out var parsedRight) ? parsedRight : 0m;

			return NormalizeUpper(op) switch
			{
				"GT" => actualValue > left,
				"GTE" => actualValue >= left,
				"LT" => actualValue < left,
				"LTE" => actualValue <= left,
				"BETWEEN" => actualValue >= left && actualValue <= right,
				"NOT_EQUALS" => actualValue != left,
				_ => actualValue == left
			};
		}

		private static string BuildReference(string prefix, long paymentEventId, string? suffix = null)
		{
			var normalizedSuffix = string.IsNullOrWhiteSpace(suffix)
				? string.Empty
				: "-" + new string(suffix.Trim().Where(char.IsLetterOrDigit).Take(16).ToArray()).ToUpperInvariant();

			return $"{prefix}-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{paymentEventId}{normalizedSuffix}";
		}

		private static string NormalizeUpper(string? value)
		{
			return string.IsNullOrWhiteSpace(value)
				? string.Empty
				: value.Trim().ToUpperInvariant();
		}

		private sealed class AmlPaymentEventContext
		{
			public long PaymentEventId { get; set; }
			public string? EventId { get; set; }
			public string? ProviderEventId { get; set; }
			public Guid? Provider { get; set; }
			public Guid? Client { get; set; }
			public Guid? ClientAccount { get; set; }
			public Guid? PaymentChannel { get; set; }
			public Guid? EventType { get; set; }
			public string? EventTypeCode { get; set; }
			public string? EventTypeName { get; set; }
			public decimal? Amount { get; set; }
			public long? CurrencyId { get; set; }
			public string? Status { get; set; }
			public string? RouteStatus { get; set; }
			public string? DeliveryStatus { get; set; }
			public string? CorrelationId { get; set; }
			public string? TraceId { get; set; }
			public string? ExternalReference { get; set; }
			public string? InstitutionReference { get; set; }
			public string? Narration { get; set; }
			public string? PayeeName { get; set; }
			public string? PayerName { get; set; }
			public string? PayerAccountMasked { get; set; }
			public string? PayerBankCode { get; set; }
			public string? AccountIdentifier { get; set; }
			public long? EventRouteId { get; set; }
			public string? RouteMode { get; set; }
			public string? EndpointType { get; set; }
		}

		private sealed class AmlCustomerRow
		{
			public long Id { get; set; }
			public Guid? Client { get; set; }
			public Guid? ClientAccount { get; set; }
			public Guid? Provider { get; set; }
			public string? CustomerReference { get; set; }
			public string? FullName { get; set; }
			public string? CustomerType { get; set; }
			public string? NationalId { get; set; }
			public string? MobileNumber { get; set; }
			public string? EmailAddress { get; set; }
			public string? CountryCode { get; set; }
			public string? RiskRating { get; set; }
			public string? KycStatus { get; set; }
			public string? ScreeningStatus { get; set; }
		}

		private sealed class AmlWatchlistRow
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? WatchlistType { get; set; }
		}

		private sealed class AmlWatchlistEntryRow
		{
			public long Id { get; set; }
			public long Watchlist { get; set; }
			public string? EntryReference { get; set; }
			public string? EntityName { get; set; }
			public string? EntityType { get; set; }
			public string? PrimaryIdentifier { get; set; }
			public string? CountryCode { get; set; }
			public string? EntryStatus { get; set; }
			public string? RiskCategory { get; set; }
		}

		private sealed class PendingMatch
		{
			public long WatchlistEntryId { get; set; }
			public string MatchReference { get; set; } = string.Empty;
			public decimal MatchScore { get; set; }
			public string MatchStatus { get; set; } = string.Empty;
			public string Disposition { get; set; } = string.Empty;
			public string? MatchedName { get; set; }
			public string? MatchedIdentifier { get; set; }
			public string ConfidenceLevel { get; set; } = string.Empty;
			public string? Description { get; set; }
		}

		private sealed class AmlGeoRiskProfileRow
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? CountryCode { get; set; }
			public string? RegionName { get; set; }
			public string? RiskRating { get; set; }
			public string? SanctionExposure { get; set; }
			public string? MonitoringLevel { get; set; }
		}

		private sealed class RiskComputation
		{
			public decimal Score { get; set; }
			public string Rating { get; set; } = "LOW";
			public string Reasons { get; set; } = string.Empty;
		}

		private sealed class CaseWorkflowResult
		{
			public long? CaseId { get; set; }
			public string? CaseReference { get; set; }
			public bool StrRequired { get; set; }
			public bool Created { get; set; }
		}

		private sealed class StrWorkflowResult
		{
			public long StrReportId { get; set; }
			public string StrReference { get; set; } = string.Empty;
			public bool Created { get; set; }
		}

		private sealed class RegulatorySubmissionWorkflowResult
		{
			public long RegulatorySubmissionId { get; set; }
			public string SubmissionReference { get; set; } = string.Empty;
			public string? SubmissionStatus { get; set; }
			public bool Created { get; set; }
		}

		private sealed class ComplianceFlowResult
		{
			public static ComplianceFlowResult Empty { get; } = new();

			public int StrReportCount { get; set; }
			public int RegulatorySubmissionCount { get; set; }
			public int SubmittedRegulatoryCount { get; set; }
			public long? StrReportId { get; set; }
			public long? RegulatorySubmissionId { get; set; }
		}

		private sealed class PendingRegulatorySubmissionRow
		{
			public long RegulatorySubmissionId { get; set; }
			public long AmlStrReport { get; set; }
			public string? SubmissionReference { get; set; }
			public string? RegulatorName { get; set; }
			public string? SubmissionType { get; set; }
			public string? SubmissionStatus { get; set; }
			public string? TransportMode { get; set; }
			public string? StrReference { get; set; }
			public string? CaseReference { get; set; }
			public string? RiskRating { get; set; }
			public string? CasePriority { get; set; }
			public string? CaseDescription { get; set; }
		}

		private sealed class SubmissionAttemptResult
		{
			public static SubmissionAttemptResult NotAttempted { get; } = new();
			public static SubmissionAttemptResult AttemptedPending { get; } = new() { Attempted = true };
			public static SubmissionAttemptResult AttemptedFailed { get; } = new() { Attempted = true };
			public static SubmissionAttemptResult AttemptedSubmitted { get; } = new() { Attempted = true, Submitted = true };

			public bool Attempted { get; set; }
			public bool Submitted { get; set; }
		}

		private sealed class AmlMonitoringRuleRow
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? RuleType { get; set; }
			public string? RuleScope { get; set; }
			public Guid? EventType { get; set; }
			public Guid? PaymentChannel { get; set; }
			public string? Severity { get; set; }
			public int? Priority { get; set; }
			public decimal? ThresholdValue { get; set; }
			public string? ThresholdWindow { get; set; }
			public string? ActionType { get; set; }
			public string? Status { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class AmlRuleConditionRow
		{
			public long Id { get; set; }
			public long AmlMonitoringRule { get; set; }
			public string? ConditionType { get; set; }
			public string? Operator { get; set; }
			public string? ConditionValue { get; set; }
			public string? SecondValue { get; set; }
			public string? LogicalGroup { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class KeyVaultItemRow
		{
			public long Id { get; set; }
			public string? SecretReference { get; set; }
			public string? Username { get; set; }
			public string? Password { get; set; }
		}
	}
}
