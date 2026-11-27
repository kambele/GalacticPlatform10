namespace ApiLayerApp.Services
{
	public sealed class CommissionProcessingResult
	{
		public bool Success { get; set; }
		public long? CommissionRunId { get; set; }
		public string Status { get; set; } = "SKIPPED";
		public string Message { get; set; } = string.Empty;
		public int AppliedRuleCount { get; set; }
		public int AllocationCount { get; set; }
	}
}
