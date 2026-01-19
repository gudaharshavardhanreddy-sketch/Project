
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FleetManagement.Models.Identity
{
    public class ApplicationRole : IdentityRole
    {
        [StringLength(256)]
        public string? Description { get; set; }
    }
}
