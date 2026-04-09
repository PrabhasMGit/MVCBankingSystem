using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.Data;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;
using System;
using System.Collections.Generic; // Required for IEnumerable
using System.Threading.Tasks;
using System.Linq; // Required for querying

namespace MVCBankingSystem.Repositories
{
	public class CustomerRepository : ICustomerRepository
	{
		private readonly ApplicationDbContext _context;

		public CustomerRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		// --- NEW METHOD: Fixes CS1061 Error in ComplianceController ---
		public async Task<IEnumerable<Customer>> GetAllAsync()
		{
			return await _context.Customers
				.Include(c => c.User)
				.Include(c => c.BankAccounts)
				.Include(c => c.Documents)
				.ToListAsync();
		}

		// Optimized to fetch everything needed for the Dashboard
		public async Task<Customer?> GetByEmailAsync(string email)
		{
			return await _context.Customers
				.Include(c => c.User)
				.Include(c => c.BankAccounts)
				.Include(c => c.Documents) // Critical for viewing KYC status
				.FirstOrDefaultAsync(c => c.User.Email == email);
		}

		public async Task<Customer?> GetByIdAsync(int id)
		{
			return await _context.Customers
				.Include(c => c.User)
				.Include(c => c.Documents) // Critical for KYC Officer view
				.Include(c => c.BankAccounts)
				.FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task<User?> GetUserByCredentialsAsync(string email, string password)
		{
			// Fetch by email only; BCrypt verification should happen in the Service layer
			return await _context.Users
				.FirstOrDefaultAsync(u => u.Email == email);
		}

		public async Task AddDocumentAsync(KycDocument document)
		{
			await _context.KycDocuments.AddAsync(document);
			await _context.SaveChangesAsync();
		}

		public async Task AddCustomerAsync(User user, Customer profile)
		{
			// Re-enabling transaction for data integrity (Banking standards)
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				// 1. Save User first to get the generated ID
				await _context.Users.AddAsync(user);
				await _context.SaveChangesAsync();

				// 2. Link Customer to the new User
				profile.UserId = user.Id;

				// 3. Save Customer Profile
				await _context.Customers.AddAsync(profile);
				await _context.SaveChangesAsync();

				await transaction.CommitAsync();
			}
			catch (Exception)
			{
				await transaction.RollbackAsync();
				throw; // Rethrow to be handled by the controller/global filter
			}
		}

		public async Task<User> Find(string email)
		{
			return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
		}

		public async Task Update(string email, string password)
		{
			User data = await Find(email);
			if (data == null) return;

			// Update both plain (for dev reference) and hashed (for security)
			data.Password = password;
			data.HashPassword = BCrypt.Net.BCrypt.HashPassword(password);

			await _context.SaveChangesAsync();
		}

		public async Task<Customer> GetByUserIdAsync(int userId)
		{
			return await _context.Customers
				.Include(c => c.Documents)
				.Include(c => c.BankAccounts)
				.FirstOrDefaultAsync(c => c.UserId == userId);
		}

		public async Task UpdateCustomerAsync(Customer customer)
		{
			_context.Customers.Update(customer);
			await _context.SaveChangesAsync();
		}
	}
}