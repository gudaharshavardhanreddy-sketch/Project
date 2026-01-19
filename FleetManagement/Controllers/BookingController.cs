using FleetManagement.Data;
using FleetManagement.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    [Authorize] // Require authentication for all actions
    public class BookingController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly FleetDbContext _context;
        private readonly ILogger<BookingController> _logger;

        public BookingController(
            UserManager<ApplicationUser> userManager, 
            FleetDbContext context,
            ILogger<BookingController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index() // Default landing page
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";
            return View("booking"); // Returns booking.cshtml view
        }

        public async Task<IActionResult> booking() // Matches booking.cshtml
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> vehicle_selection(string source, string destination, DateTime start_date, DateTime end_date)
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.UserFullName = user?.FullName ?? "Guest";

            // Store trip details in ViewBag to pass to the view
            ViewBag.Source = source;
            ViewBag.Destination = destination;
            ViewBag.StartDate = start_date.ToString("dd-MMM-yyyy");
            ViewBag.EndDate = end_date.ToString("dd-MMM-yyyy");

            // Store in TempData to persist across redirects
            TempData["Source"] = source;
            TempData["Destination"] = destination;
            TempData["StartDate"] = start_date.ToString("yyyy-MM-dd");
            TempData["EndDate"] = end_date.ToString("yyyy-MM-dd");

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> trip_confirmation(int vehicleId, string source, string destination, string start_date, string end_date)
        {
            try
            {
                _logger.LogInformation($"trip_confirmation called with vehicleId: {vehicleId}, source: {source}, destination: {destination}, start_date: {start_date}, end_date: {end_date}");

                // Validate inputs
                if (vehicleId <= 0)
                {
                    _logger.LogWarning("Invalid vehicleId: {vehicleId}", vehicleId);
                    TempData["ErrorMessage"] = "Invalid vehicle selection.";
                    return RedirectToAction("booking");
                }

                if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination))
                {
                    _logger.LogWarning("Source or destination is empty");
                    TempData["ErrorMessage"] = "Source and destination are required.";
                    return RedirectToAction("booking");
                }

                // Fetch vehicle from database
                var vehicle = await _context.Vehicles.FindAsync(vehicleId);

                if (vehicle == null)
                {
                    _logger.LogWarning("Vehicle not found for vehicleId: {vehicleId}", vehicleId);
                    TempData["ErrorMessage"] = "Vehicle not found.";
                    return RedirectToAction("booking");
                }

                _logger.LogInformation($"Vehicle found: {vehicle.Type}, Make: {vehicle.Make}, Model: {vehicle.Model}");

                // Parse dates - handle multiple formats
                DateTime startDate;
                DateTime endDate;

                if (!DateTime.TryParse(start_date, out startDate))
                {
                    _logger.LogWarning("Invalid start date format: {start_date}", start_date);
                    TempData["ErrorMessage"] = "Invalid start date format.";
                    return RedirectToAction("booking");
                }

                if (!DateTime.TryParse(end_date, out endDate))
                {
                    _logger.LogWarning("Invalid end date format: {end_date}", end_date);
                    TempData["ErrorMessage"] = "Invalid end date format.";
                    return RedirectToAction("booking");
                }

                // Calculate number of days
                int numberOfDays = (endDate - startDate).Days + 1; // +1 to include both start and end day

                if (numberOfDays <= 0)
                {
                    _logger.LogWarning("Invalid date range: start={startDate}, end={endDate}", startDate, endDate);
                    TempData["ErrorMessage"] = "End date must be after start date.";
                    return RedirectToAction("booking");
                }

                // Calculate total amount
                decimal pricePerDay = vehicle.PricePerDay;
                decimal subtotal = pricePerDay * numberOfDays;
                decimal tax = subtotal * 0.18m;     // 18% GST
                decimal totalAmount = subtotal + tax;

                _logger.LogInformation($"Calculation: {numberOfDays} days × ₹{pricePerDay} = ₹{subtotal} + tax ₹{tax} = ₹{totalAmount}");

                // Build vehicle name safely
                string vehicleName = !string.IsNullOrWhiteSpace(vehicle.Make) && !string.IsNullOrWhiteSpace(vehicle.Model)
                    ? $"{vehicle.Make} {vehicle.Model}"
                    : vehicle.Type ?? "Unknown Vehicle";

                // Pass data to view
                ViewBag.VehicleId = vehicleId;
                ViewBag.VehicleName = vehicleName;
                ViewBag.VehicleType = vehicle.Type ?? "Unknown";
                ViewBag.VehicleImage = vehicle.ImagePath ?? "/assets/sedan.jpg";
                ViewBag.RegistrationNumber = vehicle.RegistrationNumber ?? "N/A";
                ViewBag.Source = source;
                ViewBag.Destination = destination;
                ViewBag.StartDate = startDate.ToString("dd-MMM-yyyy");
                ViewBag.EndDate = endDate.ToString("dd-MMM-yyyy");
                ViewBag.NumberOfDays = numberOfDays;
                ViewBag.PricePerDay = pricePerDay;
                ViewBag.Subtotal = subtotal;
                ViewBag.Tax = tax;
                ViewBag.TotalAmount = totalAmount;

                // Store in TempData for payment page
                TempData["VehicleId"] = vehicleId;
                TempData["TotalAmount"] = totalAmount;
                TempData["StartDate"] = startDate.ToString("yyyy-MM-dd");
                TempData["EndDate"] = endDate.ToString("yyyy-MM-dd");
                TempData["Source"] = source;
                TempData["Destination"] = destination;

                _logger.LogInformation("Returning trip_confirmation view");
                return View();
            }
            catch (Exception ex)
            {
                // Log the FULL exception with stack trace
                _logger.LogError(ex, "Error in trip_confirmation: {Message}", ex.Message);
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}. Please try again.";
                return RedirectToAction("booking");
            }
        }

        public IActionResult payment()
        {
            return View();
        }

        public async Task<IActionResult> past_trips()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (customer == null)
            {
                ViewBag.UserFullName = user.FullName;
                ViewBag.Message = "Customer profile not found.";
                return View(new List<Models.Booking>());
            }

            var bookings = await _context.Bookings
                .Include(b => b.Vehicle)
                .Include(b => b.Driver)
                .ThenInclude(d => d.User)
                .Where(b => b.CustomerID == customer.CustomerID)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            ViewBag.UserFullName = user.FullName;
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (customer == null)
            {
                TempData["ErrorMessage"] = "Customer profile not found.";
                return RedirectToAction("past_trips");
            }

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingID == bookingId && b.CustomerID == customer.CustomerID);

            if (booking == null)
            {
                TempData["ErrorMessage"] = "Booking not found.";
                return RedirectToAction("past_trips");
            }

            if (booking.Status == "Pending" || booking.Status == "Confirmed")
            {
                booking.Status = "Cancelled";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking cancelled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "This booking cannot be cancelled.";
            }

            return RedirectToAction("past_trips");
        }
    }
}
