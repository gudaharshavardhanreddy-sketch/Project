using FleetManagement.Data;
using FleetManagement.Models;
using FleetManagement.Models.Identity;
using FleetManagement.Models.Finance.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController(
        FleetDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager) : Controller
    {
        private readonly FleetDbContext _context = context;
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

        public IActionResult admin_dashboard()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddManager(string fullName, string email, int managerRole)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
                {
                    TempData["ErrorMessage"] = "Full Name and Email are required.";
                    return RedirectToAction("admin_dashboard");
                }

                // Extract first name from full name
                string firstName = fullName.Split(' ')[0].Trim();
                
                // Generate username (lowercase first name)
                string username = firstName.ToLower();
                
                // Generate password (FirstName@123 with capital first letter)
                string password = char.ToUpper(firstName[0]) + firstName[1..].ToLower() + "@123";

                // Check if username already exists
                var existingUser = await _userManager.FindByNameAsync(username);
                if (existingUser != null)
                {
                    // If username exists, append a number
                    int counter = 1;
                    string newUsername = username;
                    while (await _userManager.FindByNameAsync(newUsername) != null)
                    {
                        newUsername = username + counter;
                        counter++;
                    }
                    username = newUsername;
                }

                // Check if email already exists
                var existingEmail = await _userManager.FindByEmailAsync(email);
                if (existingEmail != null)
                {
                    TempData["ErrorMessage"] = "Email is already registered.";
                    return RedirectToAction("admin_dashboard");
                }

                // Create ApplicationUser
                var managerUser = new ApplicationUser
                {
                    UserName = username,
                    Email = email,
                    NormalizedUserName = username.ToUpper(),
                    NormalizedEmail = email.ToUpper(),
                    FullName = fullName,
                    PhoneNumber = "",
                    EmailConfirmed = true,
                    CreatedOn = DateTime.UtcNow
                };

                // Create user with generated password
                var result = await _userManager.CreateAsync(managerUser, password);

                if (result.Succeeded)
                {
                    // Ensure Manager role exists
                    if (!await _roleManager.RoleExistsAsync("Manager"))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole { Name = "Manager" });
                    }

                    // Assign Manager role
                    await _userManager.AddToRoleAsync(managerUser, "Manager");

                    // Create Manager profile with selected role
                    var managerProfile = new Manager
                    {
                        UserId = managerUser.Id,
                        Role = (ManagerRole)managerRole
                    };

                    _context.Managers.Add(managerProfile);
                    await _context.SaveChangesAsync();

                    // Get role name for display
                    string roleName = ((ManagerRole)managerRole).ToString();

                    // Success message with credentials
                    TempData["SuccessMessage"] = $"Manager created successfully!<br><strong>Username:</strong> {username}<br><strong>Password:</strong> {password}<br><strong>Email:</strong> {email}<br><strong>Role:</strong> {roleName}";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create manager: " + string.Join(", ", result.Errors.Select(e => e.Description));
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction("admin_dashboard");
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
                    return RedirectToAction("admin_dashboard");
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
                        Status = DriverStatus.Available  // Now this will work!
                    };

                    _context.Drivers.Add(driverProfile);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Driver created successfully!<br><strong>Username:</strong> {username}<br><strong>Password:</strong> {password}<br><strong>Email:</strong> {email}";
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

            return RedirectToAction("admin_dashboard");
        }
    }
}
