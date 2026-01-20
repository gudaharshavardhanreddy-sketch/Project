using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetManagement.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int MaintenanceRequestID { get; set; }

        // Link to the Vehicle being reported
        public int VehicleID { get; set; }
        [ForeignKey("VehicleID")]
        public virtual Vehicle Vehicle { get; set; } = default!;

        // Link to the Driver who reported it
        public int DriverID { get; set; }
        [ForeignKey("DriverID")]
        public virtual Driver Driver { get; set; } = default!;

        [Required]
        public string IssueType { get; set; } = default!; // e.g., Engine, Oil, Tires

        [Required]
        public string Description { get; set; } = default!;

        public DateTime ReportedDate { get; set; } = DateTime.Now;

        // Status for the Manager to track (Pending, Scheduled, In Progress, Completed)
        public string Status { get; set; } = "Pending";

        // To match your Manager UI "Urgent" badge
        public bool IsUrgent { get; set; } = false;

        // NEW: scheduled maintenance date set by manager
        public DateTime? ScheduledDate { get; set; }
    }
}