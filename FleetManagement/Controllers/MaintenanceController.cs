using FleetManagement.Data;
using FleetManagement.Models;
using FleetManagement.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    [Authorize]
    public class MaintenanceController : Controller
    {
        private readonly FleetDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MaintenanceController(FleetDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReportIssue(int vehicleId, int driverId, string issueType, string description, bool isUrgent)
        {
            if (ModelState.IsValid)
            {
                var report = new MaintenanceRequest
                {
                    VehicleID = vehicleId,
                    DriverID = driverId,
                    IssueType = issueType,
                    Description = description,
                    IsUrgent = isUrgent,
                    ReportedDate = DateTime.UtcNow,
                    Status = "Pending"
                };

                _context.MaintenanceRequests.Add(report);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Report submitted successfully!" });
            }

            return Json(new { success = false, message = "Failed to submit report." });
        }

        // NEW: return driver id and list of vehicles for the current authenticated user (driver)
        [HttpGet]
        public async Task<IActionResult> GetDriverVehicles()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }

            // Find driver profile for current user (if any)
            var driver = await _context.Drivers
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.UserId == user.Id);

            // Return list of vehicles (you can adjust filter if you want vehicles assigned to this driver)
            var vehicles = await _context.Vehicles
                .AsNoTracking()
                .OrderBy(v => v.RegistrationNumber)
                .Select(v => new
                {
                    id = v.VehicleID,
                    registration = v.RegistrationNumber,
                    type = v.Type,
                    status = v.Status
                })
                .ToListAsync();

            return Json(new
            {
                success = true,
                driverId = driver?.DriverID ?? 0,
                vehicles
            });
        }
    }
}