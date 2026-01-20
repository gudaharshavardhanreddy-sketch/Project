using System;

namespace FleetManagement.Models
{
    public class Inquiry
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

        // Optional: status for internal tracking (New, Responded, Closed)
        public string Status { get; set; } = "New";
    }
}