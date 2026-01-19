using FleetManagement.Data;
using FleetManagement.Models;
using FleetManagement.Models.Identity;
using FleetManagement.Models.Finance.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly FleetDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager,
                                 RoleManager<ApplicationRole> roleManager,
                                 FleetDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string FullName, string Email, string UserName, string PhoneNumber, string Password, string ConfirmPassword)
        {
            // 1. Server-side validation
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || 
                string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password))
            {
                ViewBag.Error = "All fields are required.";
                return View();
            }

            // 2. Check if passwords match
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            // 3. Check if username or email already exists
            var existingUser = await _userManager.FindByNameAsync(UserName);
            if (existingUser != null)
            {
                ViewBag.Error = "Username is already taken.";
                return View();
            }

            var existingEmail = await _userManager.FindByEmailAsync(Email);
            if (existingEmail != null)
            {
                ViewBag.Error = "Email is already registered.";
                return View();
            }

            // 4. Create the ApplicationUser object
            var user = new ApplicationUser
            {
                UserName = UserName,
                Email = Email,
                FullName = FullName,
                PhoneNumber = PhoneNumber,
                CreatedOn = DateTime.UtcNow,
                EmailConfirmed = true // Set to true for now, or implement email confirmation
            };

            // 5. Create user with Identity (Password is AUTOMATICALLY HASHED by UserManager)
            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                try
                {
                    // 6. Ensure "Customer" role exists
                    if (!await _roleManager.RoleExistsAsync("Customer"))
                    {
                        await _roleManager.CreateAsync(new ApplicationRole { Name = "Customer" });
                    }

                    // 7. Assign "Customer" role to the new user
                    await _userManager.AddToRoleAsync(user, "Customer");

                    // 8. Create the linked Customer profile record
                    var customerProfile = new Customer 
                    { 
                        UserId = user.Id,
                        Status = CustomerStatus.Active // Set default status
                    };
                    
                    _context.Customers.Add(customerProfile);
                    await _context.SaveChangesAsync();

                    // 9. Redirect to login page with success message
                    TempData["SuccessMessage"] = "Registration successful! Please login to continue.";
                    return RedirectToAction("Login", "Account");
                }
                catch (Exception ex)
                {
                    // If customer profile creation fails, delete the user to maintain consistency
                    await _userManager.DeleteAsync(user);
                    ViewBag.Error = $"An error occurred while creating your profile: {ex.Message}";
                    return View();
                }
            }

            // 10. If Identity creation fails, show the first error
            ViewBag.Error = result.Errors.FirstOrDefault()?.Description ?? "Registration failed. Please try again.";
            return View();
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password, string userRole)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Message = "Please enter both username and password.";
                return View();
            }

            // Identity's PasswordSignInAsync automatically verifies the hashed password
            var result = await _signInManager.PasswordSignInAsync(username, password, isPersistent: false, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(username);
                if (user != null)
                {
                    // Optional: Verify user has the selected role
                    var roles = await _userManager.GetRolesAsync(user);
                    
                    if (!string.IsNullOrEmpty(userRole) && !roles.Contains(userRole, StringComparer.OrdinalIgnoreCase))
                    {
                        await _signInManager.SignOutAsync();
                        ViewBag.Message = $"You don't have access to the {userRole} dashboard.";
                        return View();
                    }

                    // Redirect based on selected role
                    return userRole?.ToLower() switch
                    {
                        "driver" => RedirectToAction("driver_dashboard", "Driver"),
                        "manager" => RedirectToAction("manager_dashboard", "Manager"),
                        "admin" => RedirectToAction("admin_dashboard", "Admin"),
                        _ => RedirectToAction("Index", "Booking") // Use Index action
                    };
                }
            }

            ViewBag.Message = "Invalid login attempt. Please check your credentials.";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}