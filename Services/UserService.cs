using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Services
{
	public class UserService
	{
		private readonly IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}

		public async Task<User?> ValidateUser(string email, string password)
		{
			var user = await _userRepository.GetByEmailAsync(email);
			// In a real project, use BCrypt or Identity for password hashing!
			if (user != null && user.Password == password)
			{
				return user;
			}
			return null;
		}


		public async Task<IEnumerable<User>> GetAllUsersAsync()
		{
			// This should call a repository method that includes the Customer profile
			return await _userRepository.GetAllWithProfilesAsync();
		}
		public async Task RegisterUser(User user)
		{
			var existing = await _userRepository.GetByEmailAsync(user.Email);
			if (existing != null) throw new Exception("User already exists!");
			//string hashpassword=BCrypt.Net.BCrypt.HashPassword(user.Password);
			await _userRepository.AddAsync(user);
			await _userRepository.SaveChangesAsync();
		}
	}
}