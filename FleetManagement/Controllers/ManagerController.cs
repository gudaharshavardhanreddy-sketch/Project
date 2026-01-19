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

        public IActionResult manager_dashboard()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDriver(string fullName, string licenseNumber, string phoneNumber)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(licenseNumber))
                {
                    TempData["ErrorMessage"] = "Full Name and License Number are required.";
                    return RedirectToAction("manager_dashboard");
                }

                // Extract first name
                string firstName = fullName.Split(' ')[0].Trim();
                
                // Generate username and password
                string username = firstName.ToLower();
                string password = char.ToUpper(firstName[0]) + firstName[1..].ToLower() + "@123";
                
                // Generate email
                string email = $"{username}@fleetmanagement.com";

                // Check if username exists
                var existingUser = await _userManager.FindByNameAsync(username);
                if (existingUser != null)
                {
                    int counter = 1;
                    string newUsername = username;
                    while (await _userManager.FindByNameAsync(newUsername) != null)
                    {
                        newUsername = username + counter;
                        counter++;
                    }
                    username = newUsername;
                    email = $"{username}@fleetmanagement.com";
                }

                // Create ApplicationUser
                var driverUser = new ApplicationUser
                {
                    UserName = username,
                    Email = email,
                    NormalizedUserName = username.ToUpper(),
                    NormalizedEmail = email.ToUpper(),
                    FullName = fullName,
                    PhoneNumber = phoneNumber ?? "",
                    EmailConfirmed = true,
                    CreatedOn = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(driverUser, password);

                if (result.Succeeded)
                {
                    // Ensure Driver role exists
                    if (!await _roleManager.RoleExistsAsync("Driver"))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole { Name = "Driver" });
                    }

                    // Assign Driver role
                    await _userManager.AddToRoleAsync(driverUser, "Driver");

                    // Create Driver profile
                    var driverProfile = new Driver
                    {
                        UserId = driverUser.Id,
                        LicenseNumber = licenseNumber,
                        Status = DriverStatus.Available
                    };

                    _context.Drivers.Add(driverProfile);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Driver created successfully!<br><strong>Username:</strong> {username}<br><strong>Password:</strong> {password}<br><strong>Email:</strong> {email}<br><strong>License:</strong> {licenseNumber}";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create driver: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("manager_dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVehicle(
            string vehicleType, 
            string registrationNumber, 
            string make, 
            string model, 
            int capacity, 
            string fuelType, 
            decimal pricePerDay, 
            int? year, 
            string? color,
            IFormFile? vehicleImage)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(vehicleType) || 
                    string.IsNullOrWhiteSpace(registrationNumber) ||
                    string.IsNullOrWhiteSpace(make) ||
                    string.IsNullOrWhiteSpace(model))
                {
                    TempData["ErrorMessage"] = "Vehicle Type, Registration Number, Make, and Model are required.";
                    return RedirectToAction("manager_dashboard");
                }

                // Check if registration number already exists
                var existingVehicle = await _context.Vehicles
                    .FirstOrDefaultAsync(v => v.RegistrationNumber == registrationNumber);

                if (existingVehicle != null)
                {
                    TempData["ErrorMessage"] = "A vehicle with this registration number already exists.";
                    return RedirectToAction("manager_dashboard");
                }

                // Handle image upload to ASSETS folder
                string? imagePath = null;
                if (vehicleImage != null && vehicleImage.Length > 0)
                {
                    // Validate image file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var extension = Path.GetExtension(vehicleImage.FileName).ToLowerInvariant();
                    
                    if (!allowedExtensions.Contains(extension))
                    {
                        TempData["ErrorMessage"] = "Only image files (JPG, PNG, GIF) are allowed.";
                        return RedirectToAction("manager_dashboard");
                    }

                    // Validate file size (5MB max)
                    if (vehicleImage.Length > 5 * 1024 * 1024)
                    {
                        TempData["ErrorMessage"] = "Image file size must be less than 5MB.";
                        return RedirectToAction("manager_dashboard");
                    }

                    // Save to wwwroot/assets folder
                    string assetsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "assets");
                    
                    // Ensure assets folder exists
                    if (!Directory.Exists(assetsFolder))
                    {
                        Directory.CreateDirectory(assetsFolder);
                    }
                    
                    // Create unique filename
                    string uniqueFileName = $"{Guid.NewGuid()}{extension}";
                    string filePath = Path.Combine(assetsFolder, uniqueFileName);

                    // Save file
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await vehicleImage.CopyToAsync(fileStream);
                    }

                    imagePath = $"/assets/{uniqueFileName}";
                }

                // Get current manager's ID
                var currentUser = await _userManager.GetUserAsync(User);
                var manager = await _context.Managers.FirstOrDefaultAsync(m => m.UserId == currentUser!.Id);

                if (manager == null)
                {
                    TempData["ErrorMessage"] = "Manager profile not found. Please contact administrator.";
                    return RedirectToAction("manager_dashboard");
                }

                // Create vehicle
                var vehicle = new Vehicle
                {
                    Type = vehicleType,
                    RegistrationNumber = registrationNumber.ToUpper(),
                    Make = make,
                    Model = model,
                    Capacity = capacity,
                    FuelType = fuelType,
                    PricePerDay = pricePerDay,
                    Year = year,
                    Color = color,
                    ImagePath = imagePath,
                    Status = "Available",
                    ManagerID = manager.ManagerID,
                    AddedDate = DateTime.Now
                };

                _context.Vehicles.Add(vehicle);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Vehicle added successfully!<br><strong>Type:</strong> {vehicleType}<br><strong>Registration:</strong> {registrationNumber}<br><strong>Model:</strong> {make} {model}<br><strong>Status:</strong> Available";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("manager_dashboard");
        }
    }
}
