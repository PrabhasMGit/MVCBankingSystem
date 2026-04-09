using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCBankingSystem.Models
{
	public class Customer
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }

		[Required(ErrorMessage = "Please Enter Name"), MaxLength(100)
		, RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z.\s]+$"
		, ErrorMessage = "Please provide valid Name")]
		public string FullName { get; set; }

		[Required(ErrorMessage = "Please Enter Mobile Number"), MaxLength(20)
		, RegularExpression(@"[6-9]{1}[0-9]{9}$"
		, ErrorMessage = "Please provide valid Mobile Number")]
		public string PhoneNumber { get; set; }

		[Required(ErrorMessage = "Please Enter mail"), MaxLength(100)
		, RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$"
		, ErrorMessage = "Please provide valid mail")]
		public string Email { get; set; }

		[Required(ErrorMessage = "Please Enter Date of Birth"),Column(TypeName = "date")]
		public DateOnly DateOfBirth { get; set; }

		[Required(ErrorMessage = "Please Provide Monthly Income"),Column(TypeName = "decimal(10,2)")]
		public decimal MonthlySalary { get; set; }

		[Required(ErrorMessage = "Please Enter Address"), MaxLength(255)
		, RegularExpression(@"^[a-zA-Z0-9\s,.-/]{10,255}$"
		, ErrorMessage = "Please provide valid address.")]
		public string Address { get; set; }

		public string AdminRemarks { get; set; } = string.Empty;

		public string OnboardingStatus { get; set; } = "NEW";
		public bool HasSavingsAccount { get; set; } = false;
		public bool HasCurrentAccount { get; set; } = false;

		public string? PendingAccountType { get; set; }
		public string? RequestedAccountType { get; set; }

		public int UserId { get; set; }
		public virtual User? User { get; set; }

		public virtual ICollection<KycDocument> Documents { get; set; } = new List<KycDocument>();

		public virtual ICollection<BankAccount> BankAccounts { get; set; } = new List<BankAccount>();
	}
}