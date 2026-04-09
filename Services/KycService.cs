using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MVCBankingSystem.Services
{
	public class KycService
	{
		private readonly IKycRepository _repo;
		private readonly AuditLogService _audit;

		public KycService(IKycRepository repo, AuditLogService audit)
		{
			_repo = repo;
			_audit = audit;
		}

		public async Task<IEnumerable<Customer>> GetQueueAsync() => await _repo.GetPendingCustomersWithDocsAsync();

		public async Task ReviewCustomer(int id, string status, string remarks, string officerEmail)
		{
			var customer = await _repo.GetCustomerWithDocsAsync(id);
			if (customer == null) return;

			// --- FIXED STATUS MAPPING ---
			// If the Controller sends "KYC_APPROVED", we save it.
			// If the Controller sends "Approved", we convert it here.
			if (status.Equals("APPROVED", StringComparison.OrdinalIgnoreCase) ||
				status.Equals("KYC_APPROVED", StringComparison.OrdinalIgnoreCase))
			{
				// This MUST be "KYC_APPROVED" so the Customer Dashboard 
				// sees it and shows the Savings/Current buttons.
				customer.OnboardingStatus = "KYC_APPROVED";
			}
			else
			{
				customer.OnboardingStatus = "REJECTED";
			}

			customer.AdminRemarks = remarks;

			await _repo.UpdateCustomerAsync(customer);
			await _repo.SaveChangesAsync();

			// Professional Audit Logging
			await _audit.LogAction("KYC_REVIEW", officerEmail, customer.FullName, $"Status: {status}. Note: {remarks}");
		}
	}
}