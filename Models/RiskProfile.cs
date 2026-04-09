
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCBankingSystem.Models
{
	public class RiskProfile
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)] // This explicitly defines the Primary Key
		public int RiskProfileId { get; set; }

		[ForeignKey("Customer")]
		public int CustomerId { get; set; }
		public virtual Customer? Customer { get; set; }

		public int Score { get; set; } // 0-100 based on your logic

		public string Level { get; set; } = String.Empty; // LOW, MEDIUM, HIGH
		public DateTime CalculatedAt { get; set; } = DateTime.Now;

		//public string RiskLevel { get; set; } = "LOW"; // LOW, MEDIUM, HIGH

	}
}