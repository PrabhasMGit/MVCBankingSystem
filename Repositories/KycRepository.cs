using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.Data;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCBankingSystem.Repositories
{
	public class KycRepository : IKycRepository
	{
		private readonly ApplicationDbContext _context;

		public KycRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		// Updated to include COMPLIANCE_PENDING to match the new dashboard workflow
		public async Task<IEnumerable<Customer>> GetPendingCustomersWithDocsAsync()
		{
			return await _context.Customers
				.Include(c => c.User)
				.Include(c => c.Documents) // Loads file paths for the KYC Officer View
				.Where(c => c.OnboardingStatus == "PENDING") // SYNCED: Matches Controllers
				.ToListAsync();
		}

		public async Task<Customer?> GetCustomerWithDocsAsync(int customerId)
		{
			return await _context.Customers
				.Include(c => c.Documents) // Loads files for a specific customer review
				.FirstOrDefaultAsync(c => c.Id == customerId);
		}

		public async Task AddDocumentAsync(KycDocument document)
		{
			await _context.KycDocuments.AddAsync(document);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateCustomerAsync(Customer customer)
		{
			_context.Customers.Update(customer);
			await _context.SaveChangesAsync();
		}

		public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
	}
}