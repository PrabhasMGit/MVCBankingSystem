using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.Data;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Repositories
{
	public class RiskRepository : IRiskRepository
	{
		private readonly ApplicationDbContext _context;
		public RiskRepository(ApplicationDbContext context) => _context = context;

		public async Task<Customer?> GetCustomerForRiskAssessmentAsync(int customerId)
		{
			return await _context.Customers
				.Include(c => c.Documents)
				.Include(c => c.User)
				.FirstOrDefaultAsync(c => c.Id == customerId);
		}

		public async Task UpdateCustomerAsync(Customer customer)
		{
			_context.Customers.Update(customer);
			await _context.SaveChangesAsync();
		}
		public async Task<IEnumerable<Customer>> GetPendingComplianceCustomersAsync()
		{
			return await _context.Customers
				.Include(c => c.User)
				.Where(c => c.OnboardingStatus == "PENDING_ACC_APPROVAL")
				.ToListAsync();
		}
		public async Task AddAsync(RiskProfile r)
		{
			_context.RiskProfiles.Add(r);
			await _context.SaveChangesAsync();
		}
	}
}