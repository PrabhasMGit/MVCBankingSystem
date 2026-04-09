using MVCBankingSystem.Models;

namespace MVCBankingSystem.ViewModels
{
	// New Wrapper Class
	public class PendingCustomerViewModel
	{
		public Customer CustomerData { get; set; }
		public string RiskLevel { get; set; }
	}

	public class ComplianceDashboardViewModel
	{
		// Change the list type to use our new wrapper
		public List<PendingCustomerViewModel> PendingFinalApproval { get; set; } = new();

		public List<Customer> PendingRisk { get; set; } = new();
	}
}