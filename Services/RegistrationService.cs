using CampusEventRegistration.Exceptions;
using CampusEventRegistration.Models;

namespace CampusEventRegistration.Services
{
    public class RegistrationService
    {
        private static List<EventRegistration> _registrations = new List<EventRegistration>();
        private static int _nextId = 1;

        public void AddRegistration(EventRegistration registration)
        {
            ArgumentNullException.ThrowIfNull(registration);
            registration.RegistrationId = _nextId++;
            _registrations.Add(registration);
        }

        public List<EventRegistration> GetAllRegistrations() { return _registrations; } 

        public EventRegistration GetRegistrationById(int id)
        {
            if (id < 1) { throw new ArgumentOutOfRangeException(nameof(id)); }
            var searchedRegistration =_registrations.Find(p => p.RegistrationId == id);
            if (searchedRegistration == null) { throw new RegistrationNotFoundException($"No registration found with id: {id}"); }
            return searchedRegistration;
        }

        public void DeleteRegistrationById(int id)
        {
            if (id < 1) { throw new ArgumentOutOfRangeException(nameof(id)); }
            var searchedRegistration = _registrations.Find(p => p.RegistrationId == id);
            if (searchedRegistration == null)
            {
                throw new RegistrationNotFoundException($"No registration found with id: {id}");
            }
            _registrations.Remove(searchedRegistration);
        }
    }
}
