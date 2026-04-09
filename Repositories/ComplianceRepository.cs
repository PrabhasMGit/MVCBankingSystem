using MVCBankingSystem.Data;
using MVCBankingSystem.Models;
using Microsoft.EntityFrameworkCore; // THIS IS THE MOST IMPORTANT ONE
using System.Linq;
using System.Threading.Tasks;

public class ComplianceRepository : IComplianceRepository
{
	private readonly ApplicationDbContext _context;
	public ComplianceRepository(ApplicationDbContext context) => _context = context;

	public async Task<List<Customer>> GetPendingAccountRequestsAsync()
	{
		return await _context.Customers
			.Where(c => c.OnboardingStatus == "COMPLIANCE_PENDING")
			.ToListAsync();
	}

	public async Task<Customer?> GetCustomerWithAccountsAsync(int customerId)
	{
		return await _context.Customers
			.Include(c => c.BankAccounts)
			.FirstOrDefaultAsync(c => c.Id == customerId);
	}

	public async Task UpdateCustomerAsync(Customer customer)
	{
		_context.Customers.Update(customer);
		await _context.SaveChangesAsync();
	}

	public async Task CreateBankAccountAsync(BankAccount account)
	{
		await _context.BankAccounts.AddAsync(account);
		await _context.SaveChangesAsync();
	}
}