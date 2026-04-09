using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCBankingSystem.Models
{
	public class BankAccount
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[Required]
		public string AccountNumber { get; set; } = string.Empty;

		[Required]
		public string AccountType { get; set; } = string.Empty; // Savings, Current

		[Column(TypeName = "decimal(10,2)")]
		public decimal Balance { get; set; } = 0.00m;

		public DateTime CreatedAt { get; set; } = DateTime.Now;

		public bool IsActive { get; set; } = true;

		// Foreign Key to Customer
		[ForeignKey("Customer")]
		public int CustomerId { get; set; }
		public virtual Customer Customer { get; set; } = null!;
	}
}