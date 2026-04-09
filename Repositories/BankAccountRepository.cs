using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.Data;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Repositories
{
	public class BankAccountRepository : IBankAccountRepository
	{
		private readonly ApplicationDbContext _context;
		public BankAccountRepository(ApplicationDbContext context) => _context = context;

		public async Task<BankAccount?> GetByAccountNumberAsync(string accNo)
			=> await _context.BankAccounts.FirstOrDefaultAsync(a => a.AccountNumber == accNo);

		public async Task<IEnumerable<BankAccount>> GetByCustomerIdAsync(int customerId)
			=> await _context.BankAccounts.Where(a => a.CustomerId == customerId).ToListAsync();

		public async Task AddAsync(BankAccount account) => await _context.BankAccounts.AddAsync(account);

		public async Task UpdateAsync(BankAccount account) => _context.BankAccounts.Update(account);

		public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
	}
}