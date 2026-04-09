using MVCBankingSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MVCBankingSystem.IRepos
{
	public interface IKycRepository
	{
		Task<IEnumerable<Customer>> GetPendingCustomersWithDocsAsync();
		Task UpdateCustomerAsync(Customer customer);
		Task<Customer?> GetCustomerWithDocsAsync(int customerId);
		Task AddDocumentAsync(KycDocument document);
		Task SaveChangesAsync();
	}
}