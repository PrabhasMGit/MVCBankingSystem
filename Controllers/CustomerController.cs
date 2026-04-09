using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.Models;
using MVCBankingSystem.Services;
using System.Collections.Generic;

namespace MVCBankingSystem.Controllers
{
	public class CustomerController : Controller
	{
		private readonly CustomerService _customerService;
		private readonly BankAccountService _accountService;

		public CustomerController(CustomerService customerService, BankAccountService accountService)
		{
			_customerService = customerService;
			_accountService = accountService;
		}

		private bool IsCustomerLoggedIn()
		{
			var role = HttpContext.Session.GetString("UserRole");
			return !string.IsNullOrEmpty(role) && role == "Customer";
		}

		public async Task<IActionResult> Index()
		{
			if (!IsCustomerLoggedIn()) return RedirectToAction("Login", "Auth");

			var userEmail = HttpContext.Session.GetString("UserEmail");
			var customer = await _customerService.GetCustomerByEmailAsync(userEmail!);

			if (customer == null) return RedirectToAction("Login", "Auth");

			// --- Pass existing account types to the View to hide/show buttons ---
			var accounts = await _accountService.GetCustomerAccountsAsync(customer.Id);
			ViewBag.ExistingAccountTypes = accounts.Select(a => a.AccountType).ToList();

			return View(customer);
		}

		// STEP 1: Upload Document Only
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UploadKyc(IFormFile kycFile, int customerId)
		{
			if (!IsCustomerLoggedIn()) return RedirectToAction("Login", "Auth");

			if (kycFile == null || kycFile.Length == 0)
			{
				TempData["Error"] = "Please select a valid file.";
				return RedirectToAction("Index");
			}

			var fileName = Guid.NewGuid() + Path.GetExtension(kycFile.FileName);
			var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads", fileName);

			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await kycFile.CopyToAsync(stream);
			}

			// Update Status to PENDING (for KYC Officer)
			var customer = await _customerService.GetCustomerByEmailAsync(HttpContext.Session.GetString("UserEmail")!);
			customer.OnboardingStatus = "PENDING";

			await _customerService.UploadDocument(customerId, "/uploads/" + fileName, "ID_Proof");
			await _customerService.UpdateCustomerProfile(customer);

			TempData["Success"] = "Documents uploaded! Waiting for KYC Officer approval.";
			return RedirectToAction("Index");
		}

		// STEP 2: Request specific account (Only enabled after KYC_APPROVED)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> RequestAccount(string accountType, int customerId)
		{
			if (!IsCustomerLoggedIn()) return RedirectToAction("Login", "Auth");

			var customer = await _customerService.GetCustomerByEmailAsync(HttpContext.Session.GetString("UserEmail")!);

			// Security: Ensure they don't already have this type
			var accounts = await _accountService.GetCustomerAccountsAsync(customerId);
			if (accounts.Any(a => a.AccountType == accountType))
			{
				TempData["Error"] = $"You already have a {accountType} account.";
				return RedirectToAction("Index");
			}

			// Update Status to COMPLIANCE_PENDING
			customer.OnboardingStatus = "COMPLIANCE_PENDING";
			customer.PendingAccountType = accountType;

			await _customerService.UpdateCustomerProfile(customer);
			TempData["Success"] = $"Request for {accountType} account sent to Compliance Officer.";
			return RedirectToAction("Index");
		}
	}
}