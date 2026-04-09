using MVCBankingSystem.Models;

public interface IComplianceRepository
{
	Task<List<Customer>> GetPendingAccountRequestsAsync();
	Task<Customer?> GetCustomerWithAccountsAsync(int customerId);
	Task UpdateCustomerAsync(Customer customer);
	Task CreateBankAccountAsync(BankAccount account);
}