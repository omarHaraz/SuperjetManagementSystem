using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SuperjetManagementSystem.Data; 
using SuperjetManagementSystem.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SuperjetManagementSystem.Controllers
{
    [Authorize]
    public class TripController : Controller
    {
        private readonly MasterContext _context;

        public TripController(MasterContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string routeName, DateTime? departureTime, string busLicense)
        {
            var tripsQuery = _context.Trips
                                     .Include(t => t.Route)
                                     .Include(t => t.Bus)
                                     .AsQueryable();

            ViewData["CurrentRouteName"] = routeName;
            ViewData["CurrentDepartureTime"] = departureTime?.ToString("yyyy-MM-dd");
            ViewData["CurrentBusLicense"] = busLicense;


            if (!string.IsNullOrEmpty(routeName))
            {
                string searchName = routeName.ToLower();
                tripsQuery = tripsQuery.Where(t => t.Route != null && t.Route.RouteName.ToLower().Contains(searchName));
            }

            if (departureTime.HasValue)
            {
                tripsQuery = tripsQuery.Where(t => t.ScheduledDeparture.Date == departureTime.Value.Date);
            }

            if (!string.IsNullOrEmpty(busLicense))
            {
                string searchLicense = busLicense.ToLower();
                tripsQuery = tripsQuery.Where(t => t.Bus != null && t.Bus.LicensePlate.ToLower().Contains(searchLicense));
            }

            var filteredTrips = await tripsQuery
                                         .OrderBy(t => t.ScheduledDeparture)
                                         .ToListAsync();

            return View(filteredTrips);
        }

        public IActionResult Create()
        {
            ReloadDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RouteId,BusId,ScheduledDeparture,ScheduledArrival")] Trip trip)
        {
            trip.TripDate = DateOnly.FromDateTime(trip.ScheduledDeparture);
            CleanModelState();

            bool isBusBusy = await CheckBusConflict(trip.BusId, trip.ScheduledDeparture, trip.ScheduledArrival, trip.TripId);
            if (isBusBusy) ModelState.AddModelError("BusId", "This bus is busy during these times!");
            if (trip.ScheduledArrival <= trip.ScheduledDeparture) ModelState.AddModelError("ScheduledArrival", "Arrival time must be after Departure time.");

            if (ModelState.IsValid)
            {
                _context.Add(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ReloadDropdowns(trip.BusId, trip.RouteId);
            return View(trip);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _context.Trips.SingleOrDefaultAsync(m => m.TripId == id);
            if (trip == null) return NotFound();

            ReloadDropdowns(trip.BusId, trip.RouteId);
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TripId,RouteId,BusId,ScheduledDeparture,ScheduledArrival")] Trip trip)
        {
            if (id != trip.TripId) return NotFound();

            trip.TripDate = DateOnly.FromDateTime(trip.ScheduledDeparture);
            CleanModelState();

            bool isBusBusy = await CheckBusConflict(trip.BusId, trip.ScheduledDeparture, trip.ScheduledArrival, trip.TripId);
            if (isBusBusy) ModelState.AddModelError("BusId", "This bus is busy during these times!");
            if (trip.ScheduledArrival <= trip.ScheduledDeparture) ModelState.AddModelError("ScheduledArrival", "Arrival time must be after Departure time.");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TripExists(trip.TripId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ReloadDropdowns(trip.BusId, trip.RouteId);
            return View(trip);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip != null)
            {
                _context.Trips.Remove(trip);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TripExists(int id)
        {
            return _context.Trips.Any(e => e.TripId == id);
        }

        private async Task<bool> CheckBusConflict(int busId, DateTime scheduledDeparture, DateTime scheduledArrival, int currentTripId = 0)
        {
            return await _context.Trips.AnyAsync(t =>
                t.TripId != currentTripId &&
                t.BusId == busId &&
                t.ScheduledDeparture < scheduledArrival &&
                t.ScheduledArrival > scheduledDeparture
            );
        }

        private void ReloadDropdowns(object selectedBus = null, object selectedRoute = null)
        {
            ViewData["BusId"] = new SelectList(_context.Buses, "BusId", "LicensePlate", selectedBus);
            ViewData["RouteId"] = new SelectList(_context.BusRoutes, "RouteId", "RouteName", selectedRoute);
        }

        private void CleanModelState()
        {
            ModelState.Remove("TripDate");
            ModelState.Remove("Bus");
            ModelState.Remove("Route");
        }
    }
}