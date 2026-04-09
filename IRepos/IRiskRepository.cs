using MVCBankingSystem.Models;

public interface IRiskRepository
{
	Task AddAsync(RiskProfile r);
	Task<Customer?> GetCustomerForRiskAssessmentAsync(int id);
	Task<IEnumerable<Customer>> GetPendingComplianceCustomersAsync();
	Task UpdateCustomerAsync(Customer customer); // Add this if missing
}