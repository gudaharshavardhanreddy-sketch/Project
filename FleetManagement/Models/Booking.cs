using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetManagement.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        // These should link to your Profile tables (Customer/Driver)
        public int CustomerID { get; set; }
        public int VehicleID { get; set; }
        public int DriverID { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Added = default!; to fix non-nullable warnings
        public string Status { get; set; } = default!;
        public string Source { get; set; } = default!;
        public string Destination { get; set; } = default!;

        public decimal TotalFare { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties - Linking to the specific Profile classes
        [ForeignKey("CustomerID")]
        public virtual Customer Customer { get; set; } = default!;

        [ForeignKey("VehicleID")]
        public virtual Vehicle Vehicle { get; set; } = default!;

        [ForeignKey("DriverID")]
        public virtual Driver Driver { get; set; } = default!;
    }
}