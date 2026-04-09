using MVCBankingSystem.Models;

namespace MVCBankingSystem.IRepos
{
	public interface IBankAccountRepository
	{
		Task<BankAccount?> GetByAccountNumberAsync(string accountNumber);
		Task<IEnumerable<BankAccount>> GetByCustomerIdAsync(int customerId);
		Task AddAsync(BankAccount account);
		Task UpdateAsync(BankAccount account);
		Task SaveChangesAsync();
	}
}