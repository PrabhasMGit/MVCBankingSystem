using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCBankingSystem.Models
{
	public class User
	{
		[Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		[Required(ErrorMessage = "Please Enter mail"), MaxLength(100)
		, RegularExpression(@"^[a-zA-Z0-9._%+-]+@gmail\.com$"
		, ErrorMessage = "Please provide valid mail")]
		public string Email { get; set; }
		[Required(ErrorMessage = "Please Enter password"), MaxLength(100)]
		public string Password { get; set; }
		public string HashPassword { get; set; }
		[MaxLength(100)]
		public string Role { get; set; } 

		public Customer? Customer { get; set; }
	}
}