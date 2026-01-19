using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetManagement.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }
        public int BookingID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; }
        public string Method { get; set; }
        public DateTime PaidAt { get; set; }

        [ForeignKey("BookingID")]
        public Booking Booking { get; set; }
    }
}
