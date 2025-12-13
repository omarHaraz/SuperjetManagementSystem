using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SuperjetManagementSystem.Data;
using SuperjetManagementSystem.Models;

namespace SuperjetManagementSystem.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly MasterContext _context;

        public BookingsController(MasterContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Tickets
                .Include(t => t.DiscountCode)
                .Include(t => t.Passenger)
                .Include(t => t.Trip)
                    .ThenInclude(tr => tr.Route);
            return View("Index", await appDbContext.ToListAsync()); 
        }

        public IActionResult Create()
        {
            ReloadDropdowns();
            return View("Create"); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int PassengerId, int TripId, int? DiscountCodeId)
        {

            var trip = await _context.Trips
                                     .Include(t => t.Bus)
                                     .Include(t => t.Route)
                                     .FirstOrDefaultAsync(t => t.TripId == TripId);

            if (trip == null || trip.Route == null)
            {
                ModelState.AddModelError("", "Selected Trip or its route details not found.");
                ReloadDropdowns();
                return View("Create");
            }

            int maxSeats = trip.Bus.SeatCapacity; 

            var existingTickets = await _context.Tickets
                                                .Where(t => t.TripId == TripId)
                                                .ToListAsync();

            int currentCount = 0;
            foreach (var t in existingTickets)
            {
                currentCount++;
            }

            if (currentCount >= maxSeats)
            {
                ModelState.AddModelError("", "This Trip is Fully Booked!");
                ReloadDropdowns();
                return View("Create");
            }



            decimal basePrice = trip.Route.BaseTicketFare;
            decimal finalPrice = basePrice;

            if (DiscountCodeId != null)
            {
                var discount = await _context.DiscountCodes.FindAsync(DiscountCodeId);

                if (discount != null && discount.IsCodeActive)
                {
                    
                    decimal discountAmount = finalPrice * (discount.DiscountPercentage / 100m);
                    finalPrice = finalPrice - discountAmount;
                }
            }

            finalPrice = Math.Round(finalPrice, 2);


            var ticket = new Ticket
            {
                PassengerId = PassengerId,
                TripId = TripId,
                DiscountCodeId = DiscountCodeId,
                PurchaseDate = DateTime.Now,
                TicketStatus = "Confirmed",
                FinalPricePaid = finalPrice,
                SeatNumber = "A" + (currentCount + 1)
            };

            _context.Add(ticket);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Passenger)
                .Include(t => t.Trip)
                .FirstOrDefaultAsync(m => m.TicketId == id);

            if (ticket == null) return NotFound();

            return View("Delete", ticket);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void ReloadDropdowns()
        {
            ViewData["DiscountCodeId"] = new SelectList(_context.DiscountCodes.Where(d => d.IsCodeActive), "DiscountCodeId", "CodeString");
            ViewData["PassengerId"] = new SelectList(_context.Passengers, "PassengerId", "FirstName");


            ViewData["TripId"] = new SelectList(
                _context.Trips.Include(t => t.Route)
                .Select(t => new
                {
                    t.TripId,
                    Display = $"{t.Route.OriginCity} to {t.Route.DestinationCity} ({t.ScheduledDeparture.ToShortTimeString()})"
                }),
                "TripId",
                "Display"
            );
        }
    }
}