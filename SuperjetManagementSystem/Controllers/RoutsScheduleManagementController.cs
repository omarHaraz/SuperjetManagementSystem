using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SuperjetManagementSystem.Data;
using SuperjetManagementSystem.Models;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SuperjetManagementSystem.Controllers
{
    [Authorize]
    public class RoutsScheduleManagementController : Controller
    {
        private readonly MasterContext _context;

        public RoutsScheduleManagementController(MasterContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var busrouts = await _context.BusRoutes.ToListAsync();
            return View(busrouts);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("RouteName", "OriginCity", "DestinationCity", "BaseTicketFare" , "IsRouteActive")] BusRoute busRoute)
        {
            if(ModelState.IsValid)
            {
                _context.BusRoutes.Add(busRoute);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(busRoute);
        }

        public async Task<IActionResult> Edit(int Id)
        {
           var busRoute = await  _context.BusRoutes.SingleOrDefaultAsync(x=>x.RouteId == Id); 
            return View(busRoute);
        }
        [HttpPost]
        public async Task<IActionResult> Edit([Bind("RouteId", "RouteName", "OriginCity", "DestinationCity", "BaseTicketFare", "IsRouteActive")] BusRoute busRoute)
        {
            if (ModelState.IsValid)
            {
                _context.Update(busRoute);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(busRoute);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var busRoute = await _context.BusRoutes.FindAsync(id);

            if (busRoute != null)
            {
                _context.BusRoutes.Remove(busRoute);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
