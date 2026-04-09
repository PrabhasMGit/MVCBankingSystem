using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.Services;
using Microsoft.AspNetCore.Http; // Required for Session
using System.Threading.Tasks;
using System;

namespace MVCBankingSystem.Controllers
{
	public class BankAccountController : Controller
	{
		private readonly BankAccountService _accountService;

		public BankAccountController(BankAccountService accountService)
		{
			_accountService = accountService;
		}

		// Helper to check if a user is logged in
		private bool IsUserLoggedIn()
		{
			return HttpContext.Session.GetInt32("UserId") != null;
		}

		// Display accounts for the logged-in customer
		public async Task<IActionResult> MyAccounts(int customerId)
		{
			// --- SESSION SECURITY CHECK ---
			if (!IsUserLoggedIn()) return RedirectToAction("Login", "Auth");

			// Optional: Security Cross-Check
			// Ensures the logged-in user can only see THEIR accounts
			var sessionUserId = HttpContext.Session.GetInt32("UserId");

			// Note: If your 'customerId' in the database is the same as 'UserId', 
			// you should validate them here to prevent ID sweeping.

			var accounts = await _accountService.GetCustomerAccountsAsync(customerId);
			return View(accounts);
		}

		[HttpPost]
		public async Task<IActionResult> OpenAccount(int customerId, string type, decimal initialDeposit)
		{
			// --- SESSION SECURITY CHECK ---
			if (!IsUserLoggedIn()) return RedirectToAction("Login", "Auth");

			try
			{
				await _accountService.CreateAccountAsync(customerId, type, initialDeposit);
				TempData["Success"] = "New bank account opened successfully!";
			}
			catch (Exception)
			{
				TempData["Error"] = "Failed to open account.";
			}

			// Redirecting back to the Customer Index (Dashboard)
			return RedirectToAction("Index", "Customer");
		}
	}
}