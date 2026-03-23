using Microsoft.AspNetCore.Mvc;
using SecurePayPortal.Models;
using System;
using System.Collections.Generic;

namespace SecurePayPortal.Controllers
{
    public class PaymentController : Controller
    {
        // In-memory list to simulate stored payments
        private static List<Payment> _payments = new List<Payment>();

        // GET: /Payment/Index
        public IActionResult Index()
        {
            // Return all dummy payments
            return View(_payments);
        }

        // GET: /Payment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Payment/Create
        [HttpPost]
        public IActionResult Create(Payment payment)
        {
            if (string.IsNullOrEmpty(payment.RecipientName) ||
                string.IsNullOrEmpty(payment.BankName) ||
                payment.Amount <= 0)
            {
                ViewBag.Error = "All fields are required and Amount must be > 0";
                return View(payment);
            }

            // Add date and store in memory
            payment.DateCreated = DateTime.Now;
            _payments.Add(payment);

            return RedirectToAction("Index");
        }
    }
}
