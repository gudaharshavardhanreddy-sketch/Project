using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FleetManagement.Models.Finance.Enums;
using FleetManagement.Models.Identity;

namespace FleetManagement.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        public string UserId { get; set; } = default!;
        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = default!;
        public CustomerStatus Status { get; set; }
    }
}