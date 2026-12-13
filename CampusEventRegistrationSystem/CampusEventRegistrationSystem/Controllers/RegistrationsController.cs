
using CampusEventRegistrationSystem.Data;
using CampusEventRegistrationSystem.Exporters;
using CampusEventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRegistrationSystem.Controllers
{
    public class RegistrationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CsvRegistrationExporter _csvExporter;
        private readonly JsonRegistrationExporter _jsonExporter;
        private readonly XmlRegistrationExporter _xmlExporter;

        public RegistrationsController(
            ApplicationDbContext context,
            CsvRegistrationExporter csvExporter,
            JsonRegistrationExporter jsonExporter,
            XmlRegistrationExporter xmlExporter)
        {
            _context = context;
            _csvExporter = csvExporter;
            _jsonExporter = jsonExporter;
            _xmlExporter = xmlExporter;
        }

        // GET: Registrations
        public async Task<IActionResult> Index()
        {
            var registrations = await _context.Registrations
                .Include(r => r.Event)
                .ToListAsync();

            return View(registrations);
        }

        // GET: Registrations/Details/5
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

            var registration = await _context.Registrations
                .FindAsync(id);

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

        // POST: Registrations/Edit/5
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
                try
                {
                    var existingRegistration = await _context.Registrations
                        .FindAsync(id);

                    if (existingRegistration == null)
                    {
                        return NotFound();
                    }

                    existingRegistration.StudentName = registration.StudentName;
                    existingRegistration.Email = registration.Email;
                    existingRegistration.ContactNumber = registration.ContactNumber;
                    existingRegistration.NumberOfParticipants = registration.NumberOfParticipants;
                    existingRegistration.ParticipationType = registration.ParticipationType;
                    existingRegistration.Comments = registration.Comments;
                    existingRegistration.EventId = registration.EventId;

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] =
                        "Registration updated successfully!";

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError(
                        "",
                        "Unable to update registration. Please try again."
                    );
                }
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

        // POST: Registrations/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            try
            {
                var registration = await _context.Registrations
                    .FindAsync(id);

                if (registration == null)
                {
                    return NotFound();
                }

                _context.Registrations.Remove(registration);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Registration cancelled successfully!";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "Unable to cancel registration. Please try again.";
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

        // POST: Registrations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Registration registration)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    registration.RegistrationDate = DateTime.Now;

                    _context.Registrations.Add(registration);

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] =
                        "Registration successfully submitted!";

                    return RedirectToAction(nameof(Create));
                }
                catch (Exception)
                {
                    ModelState.AddModelError(
                        "",
                        "Unable to save registration. Please try again."
                    );
                }
            }

            ViewBag.Events = new SelectList(
                await _context.Events.ToListAsync(),
                "EventId",
                "EventName",
                registration.EventId
            );

            return View(registration);
        }

        // Export Registrations as CSV
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var registrations = await _context.Registrations
                    .Include(r => r.Event)
                    .ToListAsync();

                var fileBytes = _csvExporter.Export(registrations);

                return File(
                    fileBytes,
                    "text/csv",
                    "Registrations.csv"
                );
            }
            catch (Exception)
            {
                return StatusCode(500, "Unable to export CSV file.");
            }
        }

        // Export Registrations as JSON
        public async Task<IActionResult> ExportJson()
        {
            try
            {
                var registrations = await _context.Registrations
                    .Include(r => r.Event)
                    .ToListAsync();

                var fileBytes = _jsonExporter.Export(registrations);

                return File(
                    fileBytes,
                    "application/json",
                    "Registrations.json"
                );
            }
            catch (Exception)
            {
                return StatusCode(500, "Unable to export JSON file.");
            }
        }

        // Export Registrations as XML
        public async Task<IActionResult> ExportXml()
        {
            try
            {
                var registrations = await _context.Registrations
                    .Include(r => r.Event)
                    .ToListAsync();

                var fileBytes = _xmlExporter.Export(registrations);

                return File(
                    fileBytes,
                    "application/xml",
                    "Registrations.xml"
                );
            }
            catch (Exception)
            {
                return StatusCode(500, "Unable to export XML file.");
            }
        }
    }
}
