using Microsoft.AspNetCore.Mvc;
using MVCBankingSystem.Models;
using MVCBankingSystem.Services;
using Microsoft.AspNetCore.Http; 
using System.Threading.Tasks;
using System;
using System.Text.Json;

namespace MVCBankingSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly CustomerService _customerService;

        public AuthController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Customer customer)
        {
            if (!ModelState.IsValid) return View(customer);

            try
            {
                // 1. DUPLICATE CHECK: Check if email exists before doing anything
                var existing = await _customerService.GetCustomerByEmailAsync(customer.Email);
                if (existing != null)
                {
                    ModelState.AddModelError("Email", "This Email is already Exist");
                    return View(customer);
                }

                // 2. AGE VALIDATION
                int age = DateTime.Now.Year - customer.DateOfBirth.Year;
                if (DateOnly.FromDateTime(DateTime.Now) < customer.DateOfBirth.AddYears(age)) age--;

                if (age < 18)
                {
                    ViewBag.Error = "You must be at least 18 years old to register.";
                    return View(customer);
                }

                // 3. DO NOT SAVE TO DB YET. Store in TempData.
                TempData["PendingCustomer"] = JsonSerializer.Serialize(customer);
                return RedirectToAction("SetCredentials", new { Email = customer.Email });
            }
            catch (Exception)
            {
                ViewBag.Error = "An error occurred. Please try again.";
                return View(customer);
            }
        }

        [HttpGet]
        public IActionResult SetCredentials(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Register");
            return View(new User { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetCredentials(User user)
        {
            // 4. FINAL SAVE: Pull from TempData and save everything now
            if (TempData["PendingCustomer"] is string customerJson)
            {
                var customer = JsonSerializer.Deserialize<Customer>(customerJson);
                
                // Now we save both Customer and User (with password) together
                await _customerService.CompleteRegistration(customer, user);

                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Registration session expired. Please register again.";
            return RedirectToAction("Register");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _customerService.GetUserDetails(email, password);

            if (user != null)
            {
                HttpContext.Session.SetString("UserEmail", user.Email ?? "Unknown");
                HttpContext.Session.SetString("UserRole", user.Role ?? "Customer");
                HttpContext.Session.SetInt32("UserId", user.Id);

                return user.Role switch
                {
                    "Admin" => RedirectToAction("Index", "Admin"),
                    "KycOfficer" => RedirectToAction("Index", "KycOfficer"),
                    "Compliance" => RedirectToAction("Index", "Compliance"),
                    _ => RedirectToAction("Index", "Customer")
                };
            }

            ViewBag.Error = "Invalid Email or Password.";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}