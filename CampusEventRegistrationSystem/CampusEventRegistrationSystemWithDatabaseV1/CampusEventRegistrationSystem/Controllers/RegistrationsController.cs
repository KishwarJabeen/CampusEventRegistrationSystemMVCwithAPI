
using CampusEventRegistrationSystem.Data;
using CampusEventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CampusEventRegistrationSystem.Controllers
{
    public class RegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegistrationsController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .ToListAsync();

            return View(registrations);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound();
            }

            return View(registration);
        }

        // GET: Registrations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations.FindAsync(id);

            if (registration == null)
            {
                return NotFound();
            }

            ViewBag.Events = new SelectList(
                await _context.Events.ToListAsync(),
                "EventId",
                "EventName",
                registration.EventId
            );

            return View(registration);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Registration registration)
        {
            if (id != registration.RegistrationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Registrations.Update(registration);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Events = new SelectList(
                await _context.Events.ToListAsync(),
                "EventId",
                "EventName",
                registration.EventId
            );

            return View(registration);
        }

        // GET: Registrations/Cancel/5
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var registration = await _context.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound();
            }

            return View(registration);
        }
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);

            if (registration != null)
            {
                _context.Registrations.Remove(registration);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Registrations/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Events = new SelectList(
                await _context.Events.ToListAsync(),
                "EventId",
                "EventName"
            );

            return View();
        }
       //Database mae save 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Registration registration)
        {
            if (ModelState.IsValid)
            {
                _context.Registrations.Add(registration);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Registration successfully submitted!";

                return RedirectToAction(nameof(Create));
            }

            ViewBag.Events = new SelectList(
                await _context.Events.ToListAsync(),
                "EventId",
                "EventName",
                registration.EventId
            );

            return View(registration);
        }

    }
}
