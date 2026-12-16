using CampusEventRegistration.Exceptions;
using CampusEventRegistration.Models;
using CampusEventRegistration.Services;
using CampusEventRegistration.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CampusEventRegistration.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly RegistrationService _registrationService;

        public RegistrationController()
        {
            _registrationService = new RegistrationService();
        }

        public IActionResult Index()
        {
            
            return View(_registrationService.GetAllRegistrations());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        [HttpPost]
        public IActionResult Create(RegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var registration = new EventRegistration
                {
                    StudentName = model.StudentName,
                    EmailAddress = model.EmailAddress,
                    ContactNumber = model.ContactNumber,
                    Event = model.Event,
                    RegistrationDate = model.RegistrationDate.Value,
                    NumberOfParticipants = model.NumberOfParticipants,
                    ParticipationType = model.ParticipationType,
                    AdditionalComments = model.AdditionalComments
                };

                _registrationService.AddRegistration(registration);

                return RedirectToAction("Index");
            }

            return View(model);
        }

        public IActionResult Details(int id)
        {
            try
            {
                var registration = _registrationService.GetRegistrationById(id);
                return View(registration);
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest("Registration ID must be a positive number.");
            }
            catch (RegistrationNotFoundException)
            {
                return NotFound("Registration not found.");
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _registrationService.DeleteRegistrationById(id);
                return RedirectToAction("Index");
            }
            catch (ArgumentOutOfRangeException)
            {
                return BadRequest("Registration ID must be a positive number.");
            }
            catch (RegistrationNotFoundException)
            {
                return NotFound("Registration not found.");
            }
        }
    }
}
