using FleetManagement.Data;
using FleetManagement.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    [Authorize]
    public class VehiclesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FleetDbContext _context;

        public VehiclesController(UserManager<ApplicationUser> userManager, FleetDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> car_options()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";

            // Get trip details from TempData and format dates
            ViewBag.Source = TempData.Peek("Source")?.ToString() ?? "Not specified";
            ViewBag.Destination = TempData.Peek("Destination")?.ToString() ?? "Not specified";
            
            // Format dates as dd-MMM-yyyy (e.g., 17-Jan-2026)
            var startDate = TempData.Peek("StartDate")?.ToString();
            var endDate = TempData.Peek("EndDate")?.ToString();
            
            ViewBag.StartDate = DateTime.TryParse(startDate, out var start) 
                ? start.ToString("dd-MMM-yyyy") 
                : "";
            ViewBag.EndDate = DateTime.TryParse(endDate, out var end) 
                ? end.ToString("dd-MMM-yyyy") 
                : "";

            // Fetch available cars from database
            var cars = await _context.Vehicles
                .Where(v => v.Type == "Car" && v.Status == "Available")
                .ToListAsync();

            return View(cars);
        }

        [HttpGet]
        public async Task<IActionResult> van_options()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";

            // Get trip details from TempData and format dates
            ViewBag.Source = TempData.Peek("Source")?.ToString() ?? "Not specified";
            ViewBag.Destination = TempData.Peek("Destination")?.ToString() ?? "Not specified";
            
            // Format dates as dd-MMM-yyyy (e.g., 17-Jan-2026)
            var startDate = TempData.Peek("StartDate")?.ToString();
            var endDate = TempData.Peek("EndDate")?.ToString();
            
            ViewBag.StartDate = DateTime.TryParse(startDate, out var start) 
                ? start.ToString("dd-MMM-yyyy") 
                : "";
            ViewBag.EndDate = DateTime.TryParse(endDate, out var end) 
                ? end.ToString("dd-MMM-yyyy") 
                : "";

            // Fetch available vans from database
            var vans = await _context.Vehicles
                .Where(v => v.Type == "Van" && v.Status == "Available")
                .ToListAsync();

            return View(vans);
        }

        [HttpGet]
        public async Task<IActionResult> bus_options()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";

            // Get trip details from TempData and format dates
            ViewBag.Source = TempData.Peek("Source")?.ToString() ?? "Not specified";
            ViewBag.Destination = TempData.Peek("Destination")?.ToString() ?? "Not specified";
            
            // Format dates as dd-MMM-yyyy (e.g., 17-Jan-2026)
            var startDate = TempData.Peek("StartDate")?.ToString();
            var endDate = TempData.Peek("EndDate")?.ToString();
            
            ViewBag.StartDate = DateTime.TryParse(startDate, out var start) 
                ? start.ToString("dd-MMM-yyyy") 
                : "";
            ViewBag.EndDate = DateTime.TryParse(endDate, out var end) 
                ? end.ToString("dd-MMM-yyyy") 
                : "";

            // Fetch available buses from database
            var buses = await _context.Vehicles
                .Where(v => v.Type == "Bus" && v.Status == "Available")
                .ToListAsync();

            return View(buses);
        }
    }
}
