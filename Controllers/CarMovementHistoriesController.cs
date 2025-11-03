using MayaAutoInventory.Data;
using MayaAutoInventory.Filters;
using MayaAutoInventory.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MayaAutoInventory.Controllers
{
    [RoleAuthorize("Admin", "Sales")]

    public class CarMovementHistoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CarMovementHistoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: CarMovementHistories
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.CarMovementHistory.Include(c => c.Car).Include(c => c.FromWarehouse).Include(c => c.MovedByUser).Include(c => c.ToWarehouse);
            return View(await appDbContext.ToListAsync());
        }

        // GET: CarMovementHistories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carMovementHistory = await _context.CarMovementHistory
                .Include(c => c.Car)
                .Include(c => c.FromWarehouse)
                .Include(c => c.MovedByUser)
                .Include(c => c.ToWarehouse)
                .FirstOrDefaultAsync(m => m.MovementID == id);
            if (carMovementHistory == null)
            {
                return NotFound();
            }

            return View(carMovementHistory);
        }

        // GET: CarMovementHistories/Create
        public IActionResult Create()
        {
            ViewData["CarID"] = new SelectList(_context.Cars, "CarID", "Make");
            ViewData["FromWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName");
            ViewData["MovedByUserID"] = new SelectList(_context.Users, "UserID", "Email");
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName");
            return View();
        }

        // POST: CarMovementHistories/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovementID,CarID,FromWarehouseID,ToWarehouseID,MovedByUserID,MovedDate,Notes")] CarMovementHistory carMovementHistory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(carMovementHistory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarID"] = new SelectList(_context.Cars, "CarID", "Make", carMovementHistory.CarID);
            ViewData["FromWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.FromWarehouseID);
            ViewData["MovedByUserID"] = new SelectList(_context.Users, "UserID", "Email", carMovementHistory.MovedByUserID);
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.ToWarehouseID);
            return View(carMovementHistory);
        }

        // GET: CarMovementHistories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carMovementHistory = await _context.CarMovementHistory.FindAsync(id);
            if (carMovementHistory == null)
            {
                return NotFound();
            }
            ViewData["CarID"] = new SelectList(_context.Cars, "CarID", "Make", carMovementHistory.CarID);
            ViewData["FromWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.FromWarehouseID);
            ViewData["MovedByUserID"] = new SelectList(_context.Users, "UserID", "Email", carMovementHistory.MovedByUserID);
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.ToWarehouseID);
            return View(carMovementHistory);
        }

        // POST: CarMovementHistories/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovementID,CarID,FromWarehouseID,ToWarehouseID,MovedByUserID,MovedDate,Notes")] CarMovementHistory carMovementHistory)
        {
            if (id != carMovementHistory.MovementID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(carMovementHistory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarMovementHistoryExists(carMovementHistory.MovementID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarID"] = new SelectList(_context.Cars, "CarID", "Make", carMovementHistory.CarID);
            ViewData["FromWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.FromWarehouseID);
            ViewData["MovedByUserID"] = new SelectList(_context.Users, "UserID", "Email", carMovementHistory.MovedByUserID);
            ViewData["ToWarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", carMovementHistory.ToWarehouseID);
            return View(carMovementHistory);
        }

        // GET: CarMovementHistories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var carMovementHistory = await _context.CarMovementHistory
                .Include(c => c.Car)
                .Include(c => c.FromWarehouse)
                .Include(c => c.MovedByUser)
                .Include(c => c.ToWarehouse)
                .FirstOrDefaultAsync(m => m.MovementID == id);
            if (carMovementHistory == null)
            {
                return NotFound();
            }

            return View(carMovementHistory);
        }

        // POST: CarMovementHistories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carMovementHistory = await _context.CarMovementHistory.FindAsync(id);
            if (carMovementHistory != null)
            {
                _context.CarMovementHistory.Remove(carMovementHistory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CarMovementHistoryExists(int id)
        {
            return _context.CarMovementHistory.Any(e => e.MovementID == id);
        }
    }
}
