using CampusEventRegistration.Models;

namespace CampusEventRegistration.Interfaces
{
    public interface IRegistrationExporter
    {
        byte[] Export(List<EventRegistration> registrations);
    }
}
