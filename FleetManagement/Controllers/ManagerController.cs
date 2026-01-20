using FleetManagement.Data;
using FleetManagement.Models;
using FleetManagement.Models.Identity;
using FleetManagement.Models.Finance.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ManagerController : Controller
    {
        private readonly FleetDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ManagerController(
            FleetDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> manager_dashboard()
        {
            // Load inquiries
            var inquiries = await _context.Inquiries
                .OrderByDescending(i => i.CreatedOn)
                .ToListAsync();

            ViewBag.Inquiries = inquiries;
            ViewBag.NewInquiryCount = inquiries.Count(i => string.Equals(i.Status, "New", StringComparison.OrdinalIgnoreCase));

            // Load maintenance requests (used if server-side rendering is ever needed)
            var maintenanceRequests = await _context.MaintenanceRequests
                .Include(m => m.Vehicle)
                .Include(m => m.Driver)
                    .ThenInclude(d => d.User)
                .OrderByDescending(m => m.ReportedDate)
                .ToListAsync();

            ViewBag.MaintenanceRequests = maintenanceRequests;
            ViewBag.PendingMaintenanceCount = maintenanceRequests.Count(m => m.Status == "Pending" || m.IsUrgent);

            return View();
        }

        // New: return partial HTML for maintenance requests (loaded when manager clicks the card)
        [HttpGet]
        public async Task<IActionResult> GetMaintenanceRequestsPartial()
        {
            var maintenanceRequests = await _context.MaintenanceRequests
                .Include(m => m.Vehicle)
                .Include(m => m.Driver)
                    .ThenInclude(d => d.User)
                .OrderByDescending(m => m.ReportedDate)
                .ToListAsync();

            return PartialView("_MaintenanceRequestsPartial", maintenanceRequests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ScheduleMaintenance(int id, DateTime scheduledDate)
        {
            try
            {
                var req = await _context.MaintenanceRequests
                    .Include(m => m.Vehicle)
                    .FirstOrDefaultAsync(m => m.MaintenanceRequestID == id);

                if (req == null)
                {
                    TempData["ErrorMessage"] = "Maintenance request not found.";
                    return RedirectToAction("manager_dashboard");
                }

                req.ScheduledDate = scheduledDate.ToUniversalTime();
                req.Status = "Scheduled";

                if (req.Vehicle != null)
                {
                    req.Vehicle.Status = "Maintenance";
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Maintenance scheduled for {req.Vehicle?.RegistrationNumber ?? ("Request #" + req.MaintenanceRequestID)} on {scheduledDate:yyyy-MM-dd}.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Failed to schedule maintenance: {ex.Message}";
            }

            return RedirectToAction("manager_dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkInquiryRead(int id)
        {
            var inquiry = await _context.Inquiries.FindAsync(id);
            if (inquiry == null)
            {
                return Json(new { success = false, message = "Inquiry not found" });
            }

            inquiry.Status = "Viewed";
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        // other existing actions (AddDriver, AddVehicle, etc.) remain unchanged...
    }
}
