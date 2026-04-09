using System.Collections.Generic;
using MVCBankingSystem.Models;

namespace MVCBankingSystem.ViewModels
{
	public class AdminDashboardViewModel
	{
		// For the list of customers including their User details
		public List<Customer> Customers { get; set; } = new List<Customer>();

		// For the filtered staff members (KycOfficer and Compliance)
		public List<User> StaffMembers { get; set; } = new List<User>();

		// For the recent activity feed
		public List<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
	}
}