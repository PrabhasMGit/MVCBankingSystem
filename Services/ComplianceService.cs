using MVCBankingSystem.Models;

public class ComplianceService
{
	private readonly IComplianceRepository _repo;

	// The name 'IComplianceRepository' here must match what you registered in Program.cs
	public ComplianceService(IComplianceRepository repo)
	{
		_repo = repo;
	}
public async Task ApproveAccountRequest(int customerId)
	{
		var customer = await _repo.GetCustomerWithAccountsAsync(customerId);
		if (customer == null || string.IsNullOrEmpty(customer.PendingAccountType)) return;

		// Logic: Generate Account Number
		string newAccNo = "APEX" + new Random().Next(1000000, 9999999);

		var newAccount = new BankAccount
		{
			AccountNumber = newAccNo,
			AccountType = customer.PendingAccountType,
			CustomerId = customer.Id,
			Balance = 500 // Opening balance bonus?
		};

		// Update Flags
		if (customer.PendingAccountType == "Savings") customer.HasSavingsAccount = true;
		else if (customer.PendingAccountType == "Current") customer.HasCurrentAccount = true;

		customer.OnboardingStatus = "ACTIVE";
		customer.PendingAccountType = null; // Reset request

		await _repo.CreateBankAccountAsync(newAccount);
		await _repo.UpdateCustomerAsync(customer);
	}
}