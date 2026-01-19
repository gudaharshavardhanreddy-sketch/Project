using FleetManagement.Data;
using FleetManagement.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container.
builder.Services.AddControllersWithViews();

// 2. Register FleetDbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<FleetDbContext>(options =>
    options.UseSqlServer(connectionString));

// 3. Register ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options => {
    options.Password.RequireDigit = true;           
    options.Password.RequiredLength = 8;         
    options.Password.RequireNonAlphanumeric = true;  
    options.Password.RequireUppercase = true; 
    options.Password.RequireLowercase = true;    
})
.AddEntityFrameworkStores<FleetDbContext>()
.AddDefaultTokenProviders();

// 3.1 Configure Cookie Settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(10);
});

var app = builder.Build();

// 4. Run Migrations & Seed Admin User Only
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    try
    {
        logger.LogInformation("Starting database migration and seeding...");
        
        var context = services.GetRequiredService<FleetDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        
        // Ensure database is created and migrations are applied
        await context.Database.MigrateAsync();
        logger.LogInformation("✅ Database migrations applied successfully.");
        
        // Seed only admin user
        await Seeders.SeedAsync(context, userManager, roleManager, configuration, logger);
        logger.LogInformation("✅ Seeding completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ An error occurred while migrating or seeding the database.");
    }
}

// 5. Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();