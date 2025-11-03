using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MayaAutoInventory.Data;
using MayaAutoInventory.Models;
using MayaAutoInventory.Filters;

namespace MayaAutoInventory.Controllers
{
    [RoleAuthorize("Admin", "Warehouse")]

    public class CarsController : Controller
    {
        private readonly AppDbContext _context;

        public CarsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Cars
        public async Task<IActionResult> Index(string searchString)
        {
            // Load all cars with related data
            var carsQuery = _context.Cars
                .Include(c => c.Warehouse)
                .Include(c => c.AddedByUser)
                .AsQueryable();

            // Filter if search string is provided
            if (!string.IsNullOrEmpty(searchString))
            {
                carsQuery = carsQuery.Where(c =>
                    (c.Make.Contains(searchString) ||
                     c.Model.Contains(searchString) ||
                     c.EngineNumber.Contains(searchString) ||
                     c.VIN.Contains(searchString) ||
                     c.Warehouse.WarehouseName.Contains(searchString) ||
                     c.Status.Contains(searchString))
                );
            }

            // Keep search text visible in the view
            ViewData["CurrentFilter"] = searchString;

            // Execute query
            var cars = await carsQuery.ToListAsync();
            return View(cars);
        }


        // GET: Cars/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = await _context.Cars
                .Include(c => c.AddedByUser)
                .Include(c => c.Warehouse)
                .FirstOrDefaultAsync(m => m.CarID == id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        // GET: Cars/Create
        public IActionResult Create()
        {
            ViewData["AddedByUserID"] = new SelectList(_context.Users, "UserID", "Email");
            ViewData["WarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName");
            return View();
        }

        // POST: Cars/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CarID,VIN,EngineNumber,Make,Model,Year,Color,Mileage,Price,Status,WarehouseID,AddedByUserID,CreatedAt,UpdatedAt")] Car car)
        {
            if (ModelState.IsValid)
            {
                _context.Add(car);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AddedByUserID"] = new SelectList(_context.Users, "UserID", "Email", car.AddedByUserID);
            ViewData["WarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", car.WarehouseID);
            return View(car);
        }

        // GET: Cars/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = await _context.Cars.FindAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            ViewData["AddedByUserID"] = new SelectList(_context.Users, "UserID", "Email", car.AddedByUserID);
            ViewData["WarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", car.WarehouseID);
            return View(car);
        }

        // POST: Cars/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CarID,VIN,EngineNumber,Make,Model,Year,Color,Mileage,Price,Status,WarehouseID,AddedByUserID,CreatedAt,UpdatedAt")] Car car)
        {
            if (id != car.CarID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(car);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarExists(car.CarID))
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
            ViewData["AddedByUserID"] = new SelectList(_context.Users, "UserID", "Email", car.AddedByUserID);
            ViewData["WarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName", car.WarehouseID);
            return View(car);
        }
        // GET: Cars/Move/5
        public async Task<IActionResult> Move(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.Warehouse)
                .FirstOrDefaultAsync(m => m.CarID == id);

            if (car == null) return NotFound();

            ViewData["WarehouseID"] = new SelectList(_context.Warehouses, "WarehouseID", "WarehouseName");
            return View(car);
        }

        // POST: Cars/Move/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(int id, int ToWarehouseID, string Notes)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            int? fromWarehouseID = car.WarehouseID;

            // Update warehouse
            car.WarehouseID = ToWarehouseID;
            car.UpdatedAt = DateTime.Now;

            // Log movement
            var movement = new CarMovementHistory
            {
                CarID = car.CarID,
                FromWarehouseID = fromWarehouseID,
                ToWarehouseID = ToWarehouseID,
                MovedByUserID = 1, // TODO: replace with logged-in user later
                MovedDate = DateTime.Now,
                Notes = Notes
            };

            _context.CarMovementHistory.Add(movement);
            _context.Update(car);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Car successfully moved!";
            return RedirectToAction(nameof(Index));
        }
        // POST: Cars/MarkSold/5
        [HttpGet]
        public async Task<IActionResult> MarkSold(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            car.Status = "Sold";
            car.UpdatedAt = DateTime.Now;

            _context.Update(car);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Car marked as sold.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Cars/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var car = await _context.Cars
                .Include(c => c.AddedByUser)
                .Include(c => c.Warehouse)
                .FirstOrDefaultAsync(m => m.CarID == id);
            if (car == null)
            {
                return NotFound();
            }

            return View(car);
        }

        // POST: Cars/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CarExists(int id)
        {
            return _context.Cars.Any(e => e.CarID == id);
        }
    }
}
