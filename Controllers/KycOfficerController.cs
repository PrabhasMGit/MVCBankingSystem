using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.Models;
using MVCBankingSystem.Services;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace MVCBankingSystem.Controllers
{
	public class KycOfficerController : Controller
	{
		private readonly KycService _kycService;

		public KycOfficerController(KycService kycService)
		{
			_kycService = kycService;
		}

		// Helper to check if the user is a logged-in KYC Officer
		private bool IsKycOfficerLoggedIn()
		{
			var role = HttpContext.Session.GetString("UserRole");
			return !string.IsNullOrEmpty(role) && role == "KycOfficer";
		}

		// GET: KycOfficer/Index
		public async Task<IActionResult> Index()
		{
			if (!IsKycOfficerLoggedIn()) return RedirectToAction("Login", "Auth");

			var pendingQueue = await _kycService.GetQueueAsync();

			// Logic: Only show customers who have uploaded documents and are waiting for identity verification
			var filteredQueue = pendingQueue
				.Where(c => c.OnboardingStatus == "PENDING")
				.ToList();

			return View(filteredQueue);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> UpdateStatus(int customerId, string status, string remarks)
		{
			if (!IsKycOfficerLoggedIn()) return RedirectToAction("Login", "Auth");

			if (customerId <= 0 || string.IsNullOrEmpty(status))
			{
				return BadRequest("Invalid request parameters.");
			}

			var officerEmail = HttpContext.Session.GetString("UserEmail") ?? "System_Kyc_Officer";

			// --- FIX: Map the View status to the Workflow status ---
			string technicalStatus;
			if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
			{
				technicalStatus = "KYC_APPROVED"; // This unlocks the buttons in Customer Dashboard
			}
			else
			{
				technicalStatus = "REJECTED"; // This allows the customer to re-upload
			}

			try
			{
				// Pass technicalStatus instead of the raw 'status' from the button
				await _kycService.ReviewCustomer(customerId, technicalStatus, remarks, officerEmail);

				TempData["Success"] = $"Document verification {status} successfully.";
			}
			catch (Exception)
			{
				TempData["Error"] = "An error occurred while updating the KYC status.";
			}

			return RedirectToAction(nameof(Index));
		}
	}

}