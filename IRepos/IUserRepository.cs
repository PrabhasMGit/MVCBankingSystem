using MVCBankingSystem.Models;

namespace MVCBankingSystem.IRepos
{
	public interface IUserRepository
	{
		Task<IEnumerable<User>> GetAllWithProfilesAsync();
		Task<User?> GetByIdAsync(int id);
		Task<User?> GetByEmailAsync(string email);
		Task AddAsync(User user);
		Task UpdateAsync(User user);
		Task SaveChangesAsync();
	}
}