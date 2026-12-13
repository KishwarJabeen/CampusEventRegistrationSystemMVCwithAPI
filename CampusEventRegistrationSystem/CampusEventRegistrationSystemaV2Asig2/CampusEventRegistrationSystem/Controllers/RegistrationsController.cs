
using CampusEventRegistrationSystem.Exporters;
using CampusEventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

namespace CampusEventRegistrationSystem.Controllers
{
    public class RegistrationsController : Controller
    {
        #region WITHOUT API (OLD CODE)

        /*
        private readonly ApplicationDbContext _context;

        public RegistrationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Old database operations were performed using _context.
        */

        #endregion

        #region WITH API (NEW CODE)

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly CsvRegistrationExporter _csvExporter;
        private readonly JsonRegistrationExporter _jsonExporter;
        private readonly XmlRegistrationExporter _xmlExporter;

        public RegistrationsController(
            IHttpClientFactory httpClientFactory,
            CsvRegistrationExporter csvExporter,
            JsonRegistrationExporter jsonExporter,
            XmlRegistrationExporter xmlExporter)
        {
            _httpClientFactory = httpClientFactory;
            _csvExporter = csvExporter;
            _jsonExporter = jsonExporter;
            _xmlExporter = xmlExporter;
        }

        // Helper method: Get Events from API for dropdown
        private async Task LoadEvents(int? selectedEventId = null)
        {
            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var events = await client.GetFromJsonAsync<List<Event>>(
                "api/Events?page=1&pageSize=1000");

            ViewBag.Events = new SelectList(
                events ?? new List<Event>(),
                "EventId",
                "EventName",
                selectedEventId
            );
        }

        // GET: Registrations
        public async Task<IActionResult> Index(int page = 1)
        {
            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var registrations = await client.GetFromJsonAsync<List<Registration>>(
                $"api/Registrations?page={page}&pageSize=5");

            ViewBag.CurrentPage = page;

            return View(registrations ?? new List<Registration>());
        }

        // GET: Registrations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var registration =
                await client.GetFromJsonAsync<Registration>(
                    $"api/Registrations/{id}");

            if (registration == null)
                return NotFound();

            return View(registration);
        }

        // GET: Registrations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var registration =
                await client.GetFromJsonAsync<Registration>(
                    $"api/Registrations/{id}");

            if (registration == null)
                return NotFound();

            await LoadEvents(registration.EventId);

            return View(registration);
        }

        // POST: Registrations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Registration registration)
        {
            if (id != registration.RegistrationId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var response = await client.PutAsJsonAsync(
                    $"api/Registrations/{id}", registration);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Registration updated successfully!";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    "",
                    "Unable to update registration. Please try again.");
            }

            await LoadEvents(registration.EventId);

            return View(registration);
        }

        // GET: Registrations/Cancel/5
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var registration =
                await client.GetFromJsonAsync<Registration>(
                    $"api/Registrations/{id}");

            if (registration == null)
                return NotFound();

            return View(registration);
        }

        // POST: Registrations/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var response = await client.DeleteAsync(
                $"api/Registrations/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] =
                    "Registration cancelled successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Unable to cancel registration. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Registrations/Create
        public async Task<IActionResult> Create()
        {
            await LoadEvents();

            return View();
        }

        // POST: Registrations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Registration registration)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var response = await client.PostAsJsonAsync(
                    "api/Registrations", registration);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] =
                        "Registration successfully submitted!";

                    return RedirectToAction(nameof(Create));
                }

                ModelState.AddModelError(
                    "",
                    "Unable to save registration. Please try again.");
            }

            await LoadEvents(registration.EventId);

            return View(registration);
        }

        // Export Registrations as CSV
        public async Task<IActionResult> ExportCsv()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var registrations =
                    await client.GetFromJsonAsync<List<Registration>>(
                        "api/Registrations?page=1&pageSize=10000");

                var fileBytes = _csvExporter.Export(
                    registrations ?? new List<Registration>());

                return File(fileBytes, "text/csv", "Registrations.csv");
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
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var registrations =
                    await client.GetFromJsonAsync<List<Registration>>(
                        "api/Registrations?page=1&pageSize=10000");

                var fileBytes = _jsonExporter.Export(
                    registrations ?? new List<Registration>());

                return File(fileBytes, "application/json", "Registrations.json");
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
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var registrations =
                    await client.GetFromJsonAsync<List<Registration>>(
                        "api/Registrations?page=1&pageSize=10000");

                var fileBytes = _xmlExporter.Export(
                    registrations ?? new List<Registration>());

                return File(fileBytes, "application/xml", "Registrations.xml");
            }
            catch (Exception)
            {
                return StatusCode(500, "Unable to export XML file.");
            }
        }

        #endregion
    }
}
