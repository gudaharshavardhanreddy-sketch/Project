using System.ComponentModel.DataAnnotations;

namespace FleetManagement.Models.Support
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; } = default!;
        public string Message { get; set; } = default!;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}