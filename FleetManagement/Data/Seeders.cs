using FleetManagement.Data;
using FleetManagement.Models;
using FleetManagement.Models.Identity;
using FleetManagement.Models.Finance.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FleetManagement.Data
{
    public static class Seeders
    {
        public static async Task SeedAsync(
            FleetDbContext db, 
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration config,
            ILogger logger)
        {
            try
            {
                // Apply pending migrations automatically
                await db.Database.MigrateAsync();
                logger.LogInformation("✅ Migrations applied successfully");

                // 1. Seed Admin Role
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    var roleResult = await roleManager.CreateAsync(new ApplicationRole { Name = "Admin" });
                    if (roleResult.Succeeded)
                    {
                        logger.LogInformation("✅ Admin role created successfully");
                    }
                    else
                    {
                        logger.LogError("❌ Failed to create Admin role: {Errors}", string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    logger.LogInformation("ℹ️ Admin role already exists");
                }

                // 2. Seed Admin User
                var adminUsername = "admin";
                var adminEmail = "admin@fleetmanagement.com";
                var adminPassword = "Admin@123";

                var existingAdmin = await userManager.FindByNameAsync(adminUsername);

                if (existingAdmin == null)
                {
                    var adminUser = new ApplicationUser
                    {
                        UserName = adminUsername,
                        Email = adminEmail,
                        NormalizedUserName = adminUsername.ToUpper(),
                        NormalizedEmail = adminEmail.ToUpper(),
                        FullName = "System Administrator",
                        PhoneNumber = "+91-9999999999",
                        EmailConfirmed = true,
                        PhoneNumberConfirmed = true,
                        CreatedOn = DateTime.UtcNow
                    };

                    var result = await userManager.CreateAsync(adminUser, adminPassword);
                    
                    if (result.Succeeded)
                    {
                        logger.LogInformation("✅ Admin user created successfully with username: {Username}", adminUsername);

                        // Assign Admin role
                        var roleAddResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                        if (roleAddResult.Succeeded)
                        {
                            logger.LogInformation("✅ Admin role assigned to user");
                        }
                        else
                        {
                            logger.LogError("❌ Failed to assign Admin role: {Errors}", string.Join(", ", roleAddResult.Errors.Select(e => e.Description)));
                        }

                        // Create Admin profile
                        var adminProfile = new Admin
                        {
                            UserId = adminUser.Id,
                            Role = AdminRole.SuperAdmin
                        };
                        
                        await db.Admins.AddAsync(adminProfile);
                        await db.SaveChangesAsync();
                        logger.LogInformation("✅ Admin profile created successfully");

                        logger.LogInformation("🎉 ADMIN CREDENTIALS - Username: {Username} | Password: {Password}", adminUsername, adminPassword);
                    }
                    else
                    {
                        logger.LogError("❌ Failed to create admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
                else
                {
                    logger.LogInformation("ℹ️ Admin user already exists with username: {Username}", adminUsername);
                    
                    // Verify admin has the role
                    var roles = await userManager.GetRolesAsync(existingAdmin);
                    if (!roles.Contains("Admin"))
                    {
                        await userManager.AddToRoleAsync(existingAdmin, "Admin");
                        logger.LogInformation("✅ Admin role added to existing user");
                    }
                    
                    // Verify admin profile exists
                    var profileExists = await db.Admins.AnyAsync(a => a.UserId == existingAdmin.Id);
                    if (!profileExists)
                    {
                        var adminProfile = new Admin
                        {
                            UserId = existingAdmin.Id,
                            Role = AdminRole.SuperAdmin
                        };
                        await db.Admins.AddAsync(adminProfile);
                        await db.SaveChangesAsync();
                        logger.LogInformation("✅ Admin profile created for existing user");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "❌ Error occurred during seeding");
                throw;
            }
        }

        // Legacy method for backward compatibility
        public static async Task SeedAsync(FleetDbContext db, string? adminUserId = null)
        {
            await db.Database.MigrateAsync();

            if (!string.IsNullOrWhiteSpace(adminUserId))
            {
                var exists = await db.Admins.AsNoTracking()
                    .AnyAsync(a => a.UserId == adminUserId);

                if (!exists)
                {
                    var profile = new Admin
                    {
                        UserId = adminUserId,
                        Role = AdminRole.SuperAdmin
                    };

                    await db.Admins.AddAsync(profile);
                    await db.SaveChangesAsync();
                }
            }
        }

        public static Task SeedAsync(FleetDbContext db, IConfiguration config)
        {
            var adminUserId = config["Seed:AdminUserId"];
            return SeedAsync(db, adminUserId);
        }
    }
}