using MVCBankingSystem.Models;

namespace MVCBankingSystem.Services
{
	public class RiskService
	{
		private readonly IRiskRepository _repo;
		public RiskService(IRiskRepository repo)
		{
			_repo = repo;
		}
		public async Task<RiskProfile> CalculateCustomerRisk(decimal monthlySalary,int id) // Added async Task
		{
			int score = 0;
			RiskProfile r;

			if (monthlySalary >= 100000)
			{
				score = 20;
				r = new RiskProfile { Level = "LOW",Score=score,CustomerId=id};
			}
			else if (monthlySalary <= 30000)
			{
				score = 60;
				r = new RiskProfile { Level = "HIGH", Score = score, CustomerId = id };
			}
			else
			{
				score = 40;
				r = new RiskProfile { Level = "MEDIUM", Score = score, CustomerId = id };
			}

			// CRITICAL: We must await this call so the DB has time to save!
			await _repo.AddAsync(r);
			return r;
		}
	}
}