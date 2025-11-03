using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MayaAutoInventory.Models
{
    public class Car
    {
        public int CarID { get; set; }

        [StringLength(100)]
        public string? VIN { get; set; }

        [StringLength(100)]
        public string? EngineNumber { get; set; }

        [Required, StringLength(50)]
        public string Make { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        [StringLength(30)]
        public string? Color { get; set; }

        public int? Mileage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Price { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; } = "Available";
        // Available / Reserved / Sold / Damaged

        public int WarehouseID { get; set; }
        public Warehouse? Warehouse { get; set; }

        public int AddedByUserID { get; set; }
        public User? AddedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public List<CarMovementHistory> MovementHistory { get; set; } = new();
    }
}
