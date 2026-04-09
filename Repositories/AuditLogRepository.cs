using MVCBankingSystem.Data;
using MVCBankingSystem.Interfaces;
using MVCBankingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace MVCBankingSystem.Repositories
{
	public class AuditLogRepository : IAuditLogRepository
	{
		private readonly ApplicationDbContext _context;
		public AuditLogRepository(ApplicationDbContext context) => _context = context;

		public async Task AddAsync(AuditLog log) => await _context.AuditLogs.AddAsync(log);

		public async Task<IEnumerable<AuditLog>> GetAllAsync()
			=> await _context.AuditLogs.OrderByDescending(l => l.Timestamp).ToListAsync();

		public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
	}
}