using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FleetManagement.Models.Finance.Enums; // Adjust namespace if different
using FleetManagement.Models.Identity;

namespace FleetManagement.Models
{
    public class Admin
    {
        [Key]
        public int AdminID { get; set; }

        // Link to ApplicationUser
        public string UserId { get; set; } = default!;
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = default!;

        public AdminRole Role { get; set; }
    }
}