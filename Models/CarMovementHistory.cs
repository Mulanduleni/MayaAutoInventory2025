using System;
using System.ComponentModel.DataAnnotations;

namespace MayaAutoInventory.Models
{
    public class CarMovementHistory
    {
        public int MovementID { get; set; }

        public int CarID { get; set; }
        public Car? Car { get; set; }

        public int? FromWarehouseID { get; set; }
        public Warehouse? FromWarehouse { get; set; }

        public int ToWarehouseID { get; set; }
        public Warehouse? ToWarehouse { get; set; }

        public int MovedByUserID { get; set; }
        public User? MovedByUser { get; set; }

        public DateTime MovedDate { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? Notes { get; set; }
    }
}
