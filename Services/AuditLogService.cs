using MVCBankingSystem.Interfaces;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Services
{
	public class AuditLogService
	{
		private readonly IAuditLogRepository _repo;
		public AuditLogService(IAuditLogRepository repo) => _repo = repo;

		public async Task LogAction(string action, string performedBy, string target, string remarks)
		{
			var log = new AuditLog
			{
				Action = action,
				PerformedBy = performedBy,
				TargetUser = target,
				Remarks = remarks,
				Timestamp = DateTime.Now
			};
			await _repo.AddAsync(log);
			await _repo.SaveChangesAsync();
		}

		public async Task<IEnumerable<AuditLog>> GetRecentLogsAsync()
		{
			return await _repo.GetAllAsync(); // Fetches sorted by newest first
		}
	}
}