using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.Data;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly ApplicationDbContext _context;

		public UserRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<User>> GetAllWithProfilesAsync()
		{
			return await _context.Users
				.Include(u => u.Customer) // Important to link the profile
				.ToListAsync();
		}

		public async Task<User?> GetByIdAsync(int id)
			=> await _context.Users.Include(u => u.Customer).FirstOrDefaultAsync(u => u.Id == id);

		public async Task<User?> GetByEmailAsync(string email)
			=> await _context.Users.Include(u => u.Customer).FirstOrDefaultAsync(u => u.Email == email);

		public async Task AddAsync(User user) => await _context.Users.AddAsync(user);

		public async Task UpdateAsync(User user) => _context.Users.Update(user);

		public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
	}
}