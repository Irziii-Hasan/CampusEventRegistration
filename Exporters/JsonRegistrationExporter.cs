using CampusEventRegistration.Interfaces;
using CampusEventRegistration.Models;
using System.Text.Json;
using System.Text;
using CampusEventRegistration.DTOs;

namespace CampusEventRegistration.Exporters
{
    public class JsonRegistrationExporter : IRegistrationExporter
    {
        public byte[] Export(List<EventRegistration> registrations)
        {
            var exportData = registrations.Select(r => new RegistrationExportDto
            {
                RegistrationId = r.RegistrationId,
                StudentName = r.StudentName,
                Email = r.Email,
                ContactNumber = r.ContactNumber,
                NumberOfParticipants = r.NumberOfParticipants,
                ParticipationType = r.ParticipationType,
                RegistrationDate = r.RegistrationDate,
                EventName = r.Event.EventName,
                EventDate = r.Event.EventDate,
                Venue = r.Event.Venue
            }).ToList();

            var json = JsonSerializer.Serialize(
                exportData,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            return Encoding.UTF8.GetBytes(json);
        }
    }
}
