using System;
using System.Threading.Tasks;
using FleetManagement.Data;
using FleetManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    public class ContactController : Controller
    {
        private readonly FleetDbContext _context;

        public ContactController(FleetDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View("contact");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(string contactName, string contactEmail, string contactSubject, string contactMessage)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(contactName) || string.IsNullOrWhiteSpace(contactEmail) || string.IsNullOrWhiteSpace(contactMessage))
                {
                    TempData["ErrorMessage"] = "Please provide your name, email and message.";
                    return RedirectToAction("Contact");
                }

                var inquiry = new Inquiry
                {
                    FullName = contactName.Trim(),
                    Email = contactEmail.Trim(),
                    Subject = contactSubject?.Trim() ?? string.Empty,
                    Message = contactMessage.Trim(),
                    CreatedOn = DateTime.UtcNow,
                    Status = "New"
                };

                await _context.Inquiries.AddAsync(inquiry);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Inquiry submitted. Wait up to 24 hours for a response.";
            }
            catch (Exception ex)
            {
                // Log the exception if you have logging configured
                TempData["ErrorMessage"] = $"An error occurred while submitting your inquiry: {ex.Message}";
            }

            return RedirectToAction("Contact");
        }
    }
}
