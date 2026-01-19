using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FleetManagement.Models 
{
    public class Vehicle
    {
        [Key]
        public int VehicleID { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Type { get; set; } = default!; // Car, Van, Bus
        
        [Required]
        [StringLength(20)]
        public string RegistrationNumber { get; set; } = default!;
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = default!; // Available, Booked, Maintenance
        
        public int Capacity { get; set; } // Seating capacity
        
        [StringLength(50)]
        public string? Make { get; set; } // Toyota, Honda, Tata, etc.
        
        [StringLength(50)]
        public string? Model { get; set; } // Innova, City, Starbus, etc.
        
        [StringLength(20)]
        public string? FuelType { get; set; } // Petrol, Diesel, Electric, CNG
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerDay { get; set; }
        
        public int? Year { get; set; } // Manufacturing year
        
        [StringLength(50)]
        public string? Color { get; set; }
        
        [StringLength(255)]
        public string? ImagePath { get; set; } // Path to uploaded vehicle image
        
        public DateTime AddedDate { get; set; } = DateTime.Now;

        // Managers are also Users in your system
        public int ManagerID { get; set; }
        [ForeignKey("ManagerID")]
        public virtual Manager Manager { get; set; } = default!;
    }
}