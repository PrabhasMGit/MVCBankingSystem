using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.Services
{
	public class CustomerService
	{
		private readonly ICustomerRepository _repo;
		private readonly AuditLogService _auditService;

		public CustomerService(ICustomerRepository repo, AuditLogService auditService)
		{
			_repo = repo;
			_auditService = auditService;
		}

		// Keep this: It's essential for the Controller to find customers by ID
		public async Task<Customer?> GetCustomerByIdAsync(int id)
		{
			return await _repo.GetByIdAsync(id);
		}

		public async Task<Customer?> GetCustomerByEmailAsync(string email)
		{
			return await _repo.GetByEmailAsync(email);
		}

		public async Task UpdateCustomerProfile(Customer customer)
		{
			if (customer == null) return;
			await _repo.UpdateCustomerAsync(customer);

			await _auditService.LogAction("PROFILE_UPDATE", customer.Email ?? "User", customer.FullName, "Updated personal details");
		}

		// --- NEW & IMPROVED REGISTRATION LOGIC ---
		// This is only called when the user FINISHES setting their password.
		// It prevents "Ghost Accounts" because it saves Customer and User at the same time.
		public async Task CompleteRegistration(Customer customer, User user)
		{
			var newUser = new User
			{
				Email = customer.Email,
				Password = user.Password,
				HashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password),
				Role = "Customer"
			};

			var profile = new Customer
			{
				FullName = customer.FullName,
				PhoneNumber = customer.PhoneNumber,
				Email = customer.Email,
				DateOfBirth = customer.DateOfBirth,
				MonthlySalary = customer.MonthlySalary,
				Address = customer.Address,
				//OnboardingStatus = "PENDING",
				AdminRemarks = "Account Created. Pending KYC Upload."
			};

			profile.User = newUser;

			// This repo call should handle adding both records in a single transaction
			await _repo.AddCustomerAsync(newUser, profile);
		}

		public async Task<User> Find(string email)
		{
			return await _repo.Find(email);
		}

		public async Task Update(string email, string password)
		{
			await _repo.Update(email, password);
		}

		public async Task UploadDocument(int customerId, string filePath, string docType)
		{
			var doc = new KycDocument
			{
				CustomerId = customerId,
				DocumentPath = filePath,
				DocumentType = docType,
				UploadedAt = DateTime.Now
			};

			await _repo.AddDocumentAsync(doc);
		}

		public async Task ProcessKycApproval(int customerId, string officerEmail, string remarks)
		{
			var customer = await _repo.GetByIdAsync(customerId);
			if (customer == null) return;

			// Sets status to ACTIVE directly after officer approval
			customer.OnboardingStatus = "ACTIVE";
			customer.AdminRemarks = remarks;

			await _repo.UpdateCustomerAsync(customer);
			await _auditService.LogAction("KYC_APPROVED", officerEmail, customer.FullName, remarks);
		}

		public async Task<User?> GetUserDetails(string email, string password)
		{
			User user = await _repo.GetUserByCredentialsAsync(email, password);
			if (user == null) return null;

			try
			{
				// Verifies raw password against the stored hash
				bool isValid = BCrypt.Net.BCrypt.Verify(password, user.HashPassword);
				return isValid ? user : null;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}