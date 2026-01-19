using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FleetManagement.Models.Finance.Enums;
using FleetManagement.Models.Identity;

namespace FleetManagement.Models
{
    public class Driver
    {
        [Key]
        public int DriverID { get; set; }

        public string UserId { get; set; } = default!;
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = default!;

        [Required, StringLength(50)]
        public string LicenseNumber { get; set; } = default!;
        public DriverStatus Status { get; set; }
        public DateTime HiredDate { get; set; } = DateTime.UtcNow;
    }
}