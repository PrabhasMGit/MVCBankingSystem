using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.IRepos;
using MVCBankingSystem.Models;
using MVCBankingSystem.Services;
using MVCBankingSystem.ViewModels; // Ensure this namespace is included
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace MVCBankingSystem.Controllers
{
	public class ComplianceController : Controller
	{
		private readonly ICustomerRepository _customerRepo;
		private readonly BankAccountService _bankAccountService;
		private readonly AuditLogService _auditService;
		private readonly RiskService _riskService;

		public ComplianceController(
			ICustomerRepository customerRepo,
			BankAccountService bankAccountService,
			AuditLogService auditService,
			RiskService riskService)
		{
			_customerRepo = customerRepo;
			_bankAccountService = bankAccountService;
			_auditService = auditService;
			_riskService = riskService;
		}

		private bool IsComplianceLoggedIn()
		{
			var role = HttpContext.Session.GetString("UserRole");
			// Matches the "Compliance" role found in your SSMS/Login logic
			return !string.IsNullOrEmpty(role) && role == "Compliance";
		}

		// GET: Compliance/Index
		public async Task<IActionResult> Index()
		{
			if (!IsComplianceLoggedIn()) return RedirectToAction("Login", "Auth");

			// 1. Get ONLY the customers who need approval
			var allCustomers = await _customerRepo.GetAllAsync();
			var filteredList = allCustomers
				.Where(c => c.OnboardingStatus == "COMPLIANCE_PENDING")
				.ToList();

			var displayList = new List<PendingCustomerViewModel>();

			// 2. Loop through ONLY the pending customers (Safe!)
			foreach (var item in filteredList)
			{
				// Calculate the risk here in the controller
				var risk = await _riskService.CalculateCustomerRisk(item.MonthlySalary,item.Id);

				displayList.Add(new PendingCustomerViewModel
				{
					CustomerData = item,
					RiskLevel = risk.Level // Store it as a simple string
				});
			}

			var viewModel = new ComplianceDashboardViewModel
			{
				PendingFinalApproval = displayList
			};

			return View(viewModel);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> FinalApprove(int id, bool approved, string remarks)
		{
			if (!IsComplianceLoggedIn()) return RedirectToAction("Login", "Auth");

			var customer = await _customerRepo.GetByIdAsync(id);
			if (customer == null) return NotFound();

			var officerEmail = HttpContext.Session.GetString("UserEmail") ?? "System_Compliance_Officer";
			customer.AdminRemarks = remarks;

			if (approved)
			{
				string accountToCreate = customer.PendingAccountType ?? "Saving";

				try
				{
					// Create account and set status to ACTIVE
					await _bankAccountService.CreateAccountAsync(customer.Id, accountToCreate, 500.00m);

					customer.OnboardingStatus = "ACTIVE";
					customer.PendingAccountType = null; // Clear request so they can pick another type later

					await _auditService.LogAction("ACCOUNT_APPROVED", officerEmail, customer.FullName, $"Approved {accountToCreate}: {remarks}");
					TempData["Success"] = $"{accountToCreate} account created successfully for {customer.FullName}.";
				}
				catch (Exception ex)
				{
					TempData["Error"] = "Account Creation Failed: " + ex.Message;
					return RedirectToAction(nameof(Index));
				}
			}
			else
			{
				customer.OnboardingStatus = "ACC_REJECTED";
				customer.PendingAccountType = null;
				await _auditService.LogAction("ACCOUNT_REJECTED", officerEmail, customer.FullName, remarks);
				TempData["Error"] = "Account request rejected.";
			}

			await _customerRepo.UpdateCustomerAsync(customer);
			return RedirectToAction(nameof(Index));
		}
	}
}