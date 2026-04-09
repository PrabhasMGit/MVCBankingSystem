using MVCBankingSystem.Models;
using System.Threading.Tasks;

namespace MVCBankingSystem.IRepos
{
	public interface ICustomerRepository
	{
		// Add this line
		Task<Customer?> GetByEmailAsync(string email);

		Task<Customer> GetByUserIdAsync(int userId);
		// Your existing methods...
		Task AddCustomerAsync(User user, Customer profile);

		Task<IEnumerable<Customer>> GetAllAsync(); // Add this line
		Task<Customer> GetByIdAsync(int id);
	
		Task<User?> GetUserByCredentialsAsync(string email, string password);
		Task UpdateCustomerAsync(Customer customer);
		Task AddDocumentAsync(KycDocument document);

		Task<User> Find(string email);
		Task Update(string email,string password);
	}
}