using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperjetManagementSystem.Data;
using SuperjetManagementSystem.Models;

namespace SuperjetManagementSystem.Controllers
{
    [Authorize]
    public class BusManagementController : Controller
    {


        private readonly MasterContext _context;

        public BusManagementController(MasterContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var Buses = await _context.Buses.ToListAsync();
            return View(Buses);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("LicensePlate", "BusModel", "SeatCapacity", "OperationalStatus", "LastMaintenanceDate")] Bus bus)
        {
            if (ModelState.IsValid)
            {
                _context.Buses.Add(bus);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(bus);
        }
        public async Task<IActionResult> Edit(int Id)
        {
            var bus = await _context.Buses.SingleOrDefaultAsync(x => x.BusId == Id);
            return View(bus);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([Bind("BusId", "LicensePlate", "BusModel", "SeatCapacity", "OperationalStatus", "LastMaintenanceDate")] Bus bus)
        {
            if (ModelState.IsValid)
            {
                _context.Update(bus);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(bus);
        }

        public async Task<IActionResult> Delete(int id) 
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus != null)
            {
                _context.Buses.Remove(bus);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
