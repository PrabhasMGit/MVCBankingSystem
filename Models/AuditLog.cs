namespace MVCBankingSystem.Models
{
	public class AuditLog
	{
		public int Id { get; set; }
		public string Action { get; set; } = string.Empty; // e.g., "KYC_APPROVED", "ACC_REJECTED"
		public string PerformedBy { get; set; } = string.Empty; // Officer Email
		public string TargetUser { get; set; } = string.Empty; // Customer Name
		public string Remarks { get; set; } = string.Empty;
		public DateTime Timestamp { get; set; } = DateTime.Now;
	}
}