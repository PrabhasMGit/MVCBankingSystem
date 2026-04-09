using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MVCBankingSystem.Services
{
	public class BankAccountService
	{
		private readonly IBankAccountRepository _repo;
		private readonly AuditLogService _audit;

		public BankAccountService(IBankAccountRepository repo, AuditLogService audit)
		{
			_repo = repo;
			_audit = audit;
		}

		public async Task<BankAccount> CreateAccountAsync(int customerId, string type, decimal initialDeposit)
		{
			// --- NEW: ANTI-DUPLICATE VALIDATION ---
			// Check if the customer already has an account of this type
			var existingAccounts = await _repo.GetByCustomerIdAsync(customerId);
			if (existingAccounts.Any(a => a.AccountType.Equals(type, StringComparison.OrdinalIgnoreCase)))
			{
				throw new InvalidOperationException($"Customer already has a {type} account.");
			}
			// ---------------------------------------

			// Generate a unique 12-digit Account Number
			// Using "ACT" + a 9-digit random number for a professional look
			string newAccNo = "ACT" + new Random().Next(100000000, 999999999).ToString();

			var account = new BankAccount
			{
				CustomerId = customerId,
				AccountNumber = newAccNo,
				AccountType = type,
				Balance = initialDeposit,
				CreatedAt = DateTime.Now,
				IsActive = true
			};

			await _repo.AddAsync(account);
			await _repo.SaveChangesAsync();

			// Log the action with the System_Auto or Officer name
			await _audit.LogAction("ACCOUNT_CREATED", "Compliance_Officer", newAccNo, $"Initial Deposit: {initialDeposit}");

			return account;
		}

		public async Task<IEnumerable<BankAccount>> GetCustomerAccountsAsync(int customerId)
		{
			return await _repo.GetByCustomerIdAsync(customerId);
		}
	}
}