using MayaAutoInventory.Data;
using MayaAutoInventory.Filters;
using MayaAutoInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MayaAutoInventory.Controllers
{
    [RoleAuthorize("Admin", "Warehouse", "Sales", "Viewer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                TotalCars = await _context.Cars.CountAsync(),
                AvailableCars = await _context.Cars.CountAsync(c => c.Status == "Available"),
                SoldCars = await _context.Cars.CountAsync(c => c.Status == "Sold"),
                StockByWarehouse = await _context.Cars
                    .Include(c => c.Warehouse)
                    .GroupBy(c => c.Warehouse.WarehouseName)
                    .Select(g => new WarehouseStockItem
                    {
                        WarehouseName = g.Key,
                        CarCount = g.Count()
                    })
                    .ToListAsync()
            };

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
