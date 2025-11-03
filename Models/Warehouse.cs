using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MayaAutoInventory.Models
{
    public class Warehouse
    {
        public int WarehouseID { get; set; }

        [Required, StringLength(100)]
        public string WarehouseName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(100)]
        public string? Manager { get; set; }

        [StringLength(50)]
        public string? ContactNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public List<Car> Cars { get; set; } = new();
    }
}
