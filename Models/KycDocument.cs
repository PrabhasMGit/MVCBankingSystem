using System;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MVCBankingSystem.Models
{
	public class KycDocument
	{
		[Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int Id { get; set; }
		public string DocumentType { get; set; } = "ID_Proof";
		[Required(ErrorMessage = "Please upload a document.")]
		public string DocumentPath { get; set; }
		public DateTime UploadedAt { get; set; } = DateTime.Now;
		public bool IsVerified { get; set; } = false;
		[ForeignKey("Customer")]
		public int CustomerId { get; set; }
		public virtual Customer Customer { get; set; } = null!;

		// Properties for form handling (No DB columns created)
		[NotMapped]
		public string SelectedAccountType { get; set; }

		[NotMapped]
		public IFormFile FileUpload { get; set; }
	}
}