using FleetManagement.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FleetManagement
{
    public class FleetDbContextFactory : IDesignTimeDbContextFactory<FleetDbContext>
    {
        public FleetDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FleetDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=FleetManagementDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False");
            return new FleetDbContext(optionsBuilder.Options);
        }
    }
}