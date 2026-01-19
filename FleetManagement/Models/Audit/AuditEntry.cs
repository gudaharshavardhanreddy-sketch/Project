using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Audit
{
    public class AuditEntry
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Action { get; set; } = default!; // e.g., "Deleted Vehicle", "Created Booking"
        public string TableName { get; set; } = default!;
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public string? OldValues { get; set; } // JSON string of data before change
        public string? NewValues { get; set; } // JSON string of data after change
    }
}