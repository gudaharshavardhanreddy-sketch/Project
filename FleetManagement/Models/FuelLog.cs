using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetManagement.Models
{
    public class FuelLog
    {
        [Key]
        public int FuelLogID { get; set; }

        public int VehicleID { get; set; }
        [ForeignKey("VehicleID")]
        public Vehicle Vehicle { get; set; }

        public decimal Liters { get; set; }
        public decimal Price { get; set; }
        public double Kilometers { get; set; }
        public DateTime LogDate { get; set; } = DateTime.Now;
    }
}
