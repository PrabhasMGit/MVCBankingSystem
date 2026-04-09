using MVCBankingSystem.Models;

namespace MVCBankingSystem.Interfaces
{
	public interface IAuditLogRepository
	{
		Task AddAsync(AuditLog log);
		Task<IEnumerable<AuditLog>> GetAllAsync();
		Task SaveChangesAsync();
	}
}