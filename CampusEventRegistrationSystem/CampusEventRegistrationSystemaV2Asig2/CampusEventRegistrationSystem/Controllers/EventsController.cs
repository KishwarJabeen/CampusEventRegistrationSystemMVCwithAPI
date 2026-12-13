
using CampusEventRegistrationSystem.Data;
using CampusEventRegistrationSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Http.Json;

namespace CampusEventRegistrationSystem.Controllers
{
    public class EventsController : Controller
    {
        //private readonly ApplicationDbContext _context;

        //public EventsController(ApplicationDbContext context)
        //{
        //    _context = context;
        //}

        //public async Task<IActionResult> Index()
        //{
        //    var events = await _context.Events.ToListAsync();

        //    return View(events);
        //}


        #region change due to API 

        private readonly IHttpClientFactory _httpClientFactory;

        public EventsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var events = await client.GetFromJsonAsync<List<Event>>(
                "api/Events?page=1&pageSize=5");

            return View(events ?? new List<Event>());
        }
        #endregion




        // Add Action
        public IActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(Event eventModel)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Events.Add(eventModel);
        //        await _context.SaveChangesAsync();

        //        return RedirectToAction(nameof(Index));
        //    }

        //    return View(eventModel);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event eventModel)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var response = await client.PostAsJsonAsync("api/Events", eventModel);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }

            return View(eventModel);
        }



        //Edit Action 

        // GET: Events/Edit/5


        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var eventModel = await _context.Events.FindAsync(id);

        //    if (eventModel == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(eventModel);
        //}



        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var eventModel = await client.GetFromJsonAsync<Event>($"api/Events/{id}");

            if (eventModel == null)
                return NotFound();

            return View(eventModel);
        }


        // POST: Events/Edit/5


        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, Event eventModel)
        //{
        //    if (id != eventModel.EventId)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        _context.Events.Update(eventModel);
        //        await _context.SaveChangesAsync();

        //        return RedirectToAction(nameof(Index));
        //    }

        //    return View(eventModel);
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Event eventModel)
        {
            if (id != eventModel.EventId)
                return NotFound();

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("CampusEventAPI");

                var response = await client.PutAsJsonAsync(
                    $"api/Events/{id}", eventModel);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }

            return View(eventModel);
        }



        // GET: Events/Details/5
        //public async Task<IActionResult> Details(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var eventModel = await _context.Events
        //        .FirstOrDefaultAsync(e => e.EventId == id);

        //    if (eventModel == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(eventModel);
        //}

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var eventModel = await client.GetFromJsonAsync<Event>($"api/Events/{id}");

            if (eventModel == null)
                return NotFound();

            return View(eventModel);
        }


        //Delete Event

        // GET: Events/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var eventModel = await _context.Events
        //        .FirstOrDefaultAsync(e => e.EventId == id);

        //    if (eventModel == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(eventModel);
        //}


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var eventModel = await client.GetFromJsonAsync<Event>($"api/Events/{id}");

            if (eventModel == null)
                return NotFound();

            return View(eventModel);
        }

        // POST: Events/Delete/5

        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var eventModel = await _context.Events.FindAsync(id);

        //    if (eventModel != null)
        //    {
        //        bool hasRegistrations = await _context.Registrations
        //            .AnyAsync(r => r.EventId == id);

        //        if (hasRegistrations)
        //        {
        //            TempData["ErrorMessage"] =
        //                "This event cannot be deleted because registrations already exist.";

        //            return RedirectToAction(nameof(Index));
        //        }

        //        _context.Events.Remove(eventModel);

        //        await _context.SaveChangesAsync();
        //    }

        //    return RedirectToAction(nameof(Index));
        //}



        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = _httpClientFactory.CreateClient("CampusEventAPI");

            var response = await client.DeleteAsync($"api/Events/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["ErrorMessage"] =
                    "Event cannot be deleted because registrations already exist.";

                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
