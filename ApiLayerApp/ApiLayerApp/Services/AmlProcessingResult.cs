namespace ApiLayerApp.Services
{
	public sealed class AmlProcessingResult
	{
		public bool Success { get; set; }
		public string Status { get; set; } = "SKIPPED";
		public string Message { get; set; } = string.Empty;
		public long? AmlCustomerId { get; set; }
		public long? RiskAssessmentId { get; set; }
		public decimal? RiskScore { get; set; }
		public string? RiskRating { get; set; }
		public int ScreeningRequestCount { get; set; }
		public int MatchCount { get; set; }
		public int AlertCount { get; set; }
		public int CaseCount { get; set; }
		public int StrReportCount { get; set; }
		public int RegulatorySubmissionCount { get; set; }
		public int SubmittedRegulatoryCount { get; set; }
		public long? StrReportId { get; set; }
		public long? RegulatorySubmissionId { get; set; }
		public bool ShouldBlockProcessing { get; set; }
	}
}
