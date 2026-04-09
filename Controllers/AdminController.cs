using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.Models;
using MVCBankingSystem.ViewModels;
using MVCBankingSystem.Services;
using Microsoft.AspNetCore.Http; // Required for Session
using System.Threading.Tasks;
using System.Linq;
using System;

namespace MVCBankingSystem.Controllers
{
	public class AdminController : Controller
	{
		private readonly UserService _userService;
		private readonly CustomerService _customerService;
		private readonly AuditLogService _auditService;

		public AdminController(
			UserService userService,
			CustomerService customerService,
			AuditLogService auditService)
		{
			_userService = userService;
			_customerService = customerService;
			_auditService = auditService;
		}

		// Helper to check if the user is a logged-in Admin
		private bool IsAdminLoggedIn()
		{
			var role = HttpContext.Session.GetString("UserRole");
			return !string.IsNullOrEmpty(role) && role == "Admin";
		}

		// GET: Admin/Index
		public async Task<IActionResult> Index()
		{
			// --- SESSION SECURITY CHECK ---
			if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Auth");

			var allUsers = await _userService.GetAllUsersAsync();
			var logs = await _auditService.GetRecentLogsAsync();

			var viewModel = new AdminDashboardViewModel
			{
				Customers = allUsers.Where(u => u.Role == "Customer" && u.Customer != null)
									.Select(u => u.Customer).ToList(),

				StaffMembers = allUsers.Where(u => u.Role == "KycOfficer" || u.Role == "Compliance")
									   .ToList(),

				AuditLogs = logs.Take(15).ToList()
			};

			return View(viewModel);
		}

		// POST: Admin/RegisterOfficer
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> RegisterOfficer(string email, string password, string role)
		{
			// --- SESSION SECURITY CHECK ---
			if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Auth");

			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
			{
				TempData["Error"] = "Email and Password are required.";
				return RedirectToAction(nameof(Index));
			}

			try
			{
				var newOfficer = new User
				{
					Email = email,
					Password = password,
					HashPassword = BCrypt.Net.BCrypt.HashPassword(password),
					Role = role
				};

				await _userService.RegisterUser(newOfficer);

				// --- UPDATED: Get Admin Email from Session ---
				var adminEmail = HttpContext.Session.GetString("UserEmail") ?? "Super_Admin";
				await _auditService.LogAction("OFFICER_REGISTRATION", adminEmail, email, $"Registered as {role}");

				TempData["Success"] = $"{role} account created successfully for {email}!";
			}
			catch (Exception ex)
			{
				TempData["Error"] = "Failed to register officer: " + ex.Message;
			}

			return RedirectToAction(nameof(Index));
		}

		// Action to approve KYC
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ApproveKyc(int id)
		{
			// --- SESSION SECURITY CHECK ---
			if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Auth");

			// --- UPDATED: Get Admin Email from Session ---
			var adminEmail = HttpContext.Session.GetString("UserEmail") ?? "Super_Admin";
			await _customerService.ProcessKycApproval(id, adminEmail, "Direct Admin Approval");

			TempData["Success"] = "Customer KYC approved by Admin.";
			return RedirectToAction(nameof(Index));
		}
	}
}