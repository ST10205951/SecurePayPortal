using Microsoft.AspNetCore.Mvc;
using SecurePayPortal.Models;
using System.Collections.Generic;
using System.Linq;

namespace SecurePayPortal.Controllers
{
    public class AccountController : Controller
    {
        // In-memory list to simulate registered users
        private static List<User> _users = new List<User>();

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (string.IsNullOrEmpty(user.FullName) ||
                string.IsNullOrEmpty(user.Email) ||
                string.IsNullOrEmpty(user.PasswordHash))
            {
                ViewBag.Error = "All fields are required";
                return View(user);
            }

            // Check if email is already registered
            if (_users.Any(u => u.Email == user.Email))
            {
                ViewBag.Error = "Email already registered";
                return View(user);
            }

            // Hash the password (optional, you can store plain for testing)
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);

            _users.Add(user);

            // Redirect to Login
            return RedirectToAction("Login");
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _users.FirstOrDefault(u => u.Email == email);

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            {
                // Successful login, redirect to Payments page
                return RedirectToAction("Index", "Payment");
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }
    }
}
