using MVCBankingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace MVCBankingSystem.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

		public DbSet<User> Users { get; set; }
		public DbSet<Customer> Customers { get; set; }
		public DbSet<BankAccount> BankAccounts { get; set; }

		public DbSet<RiskProfile> RiskProfiles { get; set; }
		public DbSet<AuditLog> AuditLogs { get; set; }
		public DbSet<KycDocument> KycDocuments { get; set; } // Assuming you made a basic KycDocument model
	}
}