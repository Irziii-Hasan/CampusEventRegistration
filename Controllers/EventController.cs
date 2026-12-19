
using CampusEventRegistration.Data;
using CampusEventRegistration.Models;
using CampusEventRegistration.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRegistration.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all events
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events.ToListAsync();
            return View(events);
        }

        // Show event details
        public async Task<IActionResult> Details(int id)
        {
            var eventItem = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (eventItem == null)
                return NotFound();

            var viewModel = new EventViewModel
            {
                EventId = eventItem.EventId,
                EventName = eventItem.EventName,
                Description = eventItem.Description,
                EventDate = eventItem.EventDate,
                Venue = eventItem.Venue,
                AvailableSeats = eventItem.AvailableSeats
            };

            return View(viewModel);
        }

        // Show create form
        [HttpGet]
        public IActionResult Create()
        {
            return View(new EventViewModel());
        }

        // Save new event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var eventItem = new Event
                {
                    EventName = viewModel.EventName,
                    Description = viewModel.Description,
                    EventDate = viewModel.EventDate,
                    Venue = viewModel.Venue,
                    AvailableSeats = viewModel.AvailableSeats
                };

                _context.Events.Add(eventItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Event created successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // Show edit form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var eventItem = await _context.Events.FindAsync(id);

            if (eventItem == null)
                return NotFound();

            var viewModel = new EventViewModel
            {
                EventId = eventItem.EventId,
                EventName = eventItem.EventName,
                Description = eventItem.Description,
                EventDate = eventItem.EventDate,
                Venue = eventItem.Venue,
                AvailableSeats = eventItem.AvailableSeats
            };

            return View(viewModel);
        }

        // Save edited event
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EventViewModel viewModel)
        {
            if (id != viewModel.EventId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var eventItem = await _context.Events.FindAsync(id);

                if (eventItem == null)
                    return NotFound();

                eventItem.EventName = viewModel.EventName;
                eventItem.Description = viewModel.Description;
                eventItem.EventDate = viewModel.EventDate;
                eventItem.Venue = viewModel.Venue;
                eventItem.AvailableSeats = viewModel.AvailableSeats;

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Event updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        // Show delete confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var eventItem = await _context.Events
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (eventItem == null)
                return NotFound();

            return View(eventItem);
        }

        // Delete event
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var eventItem = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (eventItem == null)
                return NotFound();

            if (eventItem.Registrations.Any())
            {
                ModelState.AddModelError("", "Cannot delete this event because registrations exist.");
                return View("Delete", eventItem);
            }

            _context.Events.Remove(eventItem);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Event deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
