
using CampusEventRegistration.Data;
using CampusEventRegistration.Exporters;
using CampusEventRegistration.Interfaces;
using CampusEventRegistration.Models;
using CampusEventRegistration.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace CampusEventRegistration.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public RegistrationController(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<IActionResult> Index()
        {
            var registrations = await _applicationDbContext.Registrations
                .Include(r => r.Event)
                .ToListAsync();

            return View(registrations);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new RegistrationViewModel();

            await LoadEvents(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var registration = new EventRegistration
                {
                    StudentName = model.StudentName,
                    Email = model.Email,
                    ContactNumber = model.ContactNumber,
                    EventId = model.EventId,
                    NumberOfParticipants = model.NumberOfParticipants,
                    ParticipationType = model.ParticipationType,
                    Comments = model.Comments,
                    RegistrationDate = DateTime.Now
                };

                _applicationDbContext.Registrations.Add(registration);
                await _applicationDbContext.SaveChangesAsync();
                TempData["SuccessMessage"] = "Registration created successfully.";
                return RedirectToAction("Index");
            }

            await LoadEvents(model);

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Registration ID must be a positive number.");
            }

            var registration = await _applicationDbContext.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound("Registration not found.");
            }

            return View(registration);
        }

        // Show Edit Registration Form
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Registration ID must be a positive number.");
            }

            var registration = await _applicationDbContext.Registrations
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound("Registration not found.");
            }

            var model = new RegistrationViewModel
            {
                StudentName = registration.StudentName,
                Email = registration.Email,
                ContactNumber = registration.ContactNumber,
                EventId = registration.EventId,
                NumberOfParticipants = registration.NumberOfParticipants,
                ParticipationType = registration.ParticipationType,
                Comments = registration.Comments
            };

            await LoadEvents(model);

            return View(model);
        }

        // Save Edited Registration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RegistrationViewModel model)
        {
            if (id <= 0)
            {
                return BadRequest("Registration ID must be a positive number.");
            }

            if (ModelState.IsValid)
            {
                var registration = await _applicationDbContext.Registrations
                    .FirstOrDefaultAsync(r => r.RegistrationId == id);

                if (registration == null)
                {
                    return NotFound("Registration not found.");
                }

                registration.StudentName = model.StudentName;
                registration.Email = model.Email;
                registration.ContactNumber = model.ContactNumber;
                registration.EventId = model.EventId;
                registration.NumberOfParticipants = model.NumberOfParticipants;
                registration.ParticipationType = model.ParticipationType;
                registration.Comments = model.Comments;

                await _applicationDbContext.SaveChangesAsync();
                TempData["SuccessMessage"] = "Registration updated successfully.";
                return RedirectToAction("Index");
            }

            await LoadEvents(model);

            return View(model);
        }

        // Show Delete Confirmation
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Registration ID must be a positive number.");
            }

            var registration = await _applicationDbContext.Registrations
                .Include(r => r.Event)
                .FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound("Registration not found.");
            }

            return View(registration);
        }

        // Delete Registration
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Registration ID must be a positive number.");
            }

            var registration = await _applicationDbContext.Registrations
                .FindAsync(id);

            if (registration == null)
            {
                return NotFound("Registration not found.");
            }

            _applicationDbContext.Registrations.Remove(registration);

            await _applicationDbContext.SaveChangesAsync();
            TempData["SuccessMessage"] = "Registration Deleted successfully.";
            return RedirectToAction("Index");
        }

        private async Task LoadEvents(RegistrationViewModel model)
        {
            model.Events = await _applicationDbContext.Events
                .Select(e => new SelectListItem
                {
                    Value = e.EventId.ToString(),
                    Text = e.EventName
                })
                .ToListAsync();
        }



        public async Task<IActionResult> Export(string format)
        {
            try
            {
                var registrations = await _applicationDbContext.Registrations
                    .Include(r => r.Event)
                    .ToListAsync();

                var (exporter, contentType, fileName) = GetExporter(format);

                if (exporter == null)
                {
                    return BadRequest("Invalid export format.");
                }

                byte[] fileBytes = exporter.Export(registrations);

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception)
            {
                return Problem("An error occurred while exporting registrations. Please try again.");
            }
        }

        private (IRegistrationExporter? exporter, string contentType, string fileName)
            GetExporter(string format)
        {
            switch (format.ToLower())
            {
                case "csv":
                    return (new CsvRegistrationExporter(), "text/csv", "registrations.csv");

                case "json":
                    return (new JsonRegistrationExporter(), "application/json", "registrations.json");

                case "xml":
                    return (new XmlRegistrationExporter(), "application/xml", "registrations.xml");

                default:
                    return (null, "", "");
            }
        }

    }
}
