namespace MayaAutoInventory.Models
{
    public class DashboardViewModel
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int SoldCars { get; set; }

        public List<WarehouseStockItem> StockByWarehouse { get; set; } = new();
    }

    public class WarehouseStockItem
    {
        public string WarehouseName { get; set; } = string.Empty;
        public int CarCount { get; set; }
    }
}
