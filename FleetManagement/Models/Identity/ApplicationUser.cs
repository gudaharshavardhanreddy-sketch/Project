using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using FleetManagement.Models;

namespace FleetManagement.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(128)]
        public string FullName { get; set; } = default!;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // Navigation properties to your specific tables
        public virtual Customer? CustomerProfile { get; set; }
        public virtual Driver? DriverProfile { get; set; }
        public virtual Manager? ManagerProfile { get; set; }
        public virtual Admin? AdminProfile { get; set; }
    }
}