
using CampusEventRegistration.DTOs;
using CampusEventRegistration.Interfaces;
using CampusEventRegistration.Models;
using System.Text;

namespace CampusEventRegistration.Exporters
{
    public class CsvRegistrationExporter : IRegistrationExporter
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

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("RegistrationId,StudentName,Email,ContactNumber,NumberOfParticipants,ParticipationType,RegistrationDate,EventName,EventDate,Venue");

            foreach (var registration in exportData)
            {
                csv.AppendLine($"{registration.RegistrationId},{registration.StudentName},{registration.Email},{registration.ContactNumber},{registration.NumberOfParticipants},{registration.ParticipationType},{registration.RegistrationDate},{registration.EventName},{registration.EventDate},{registration.Venue}");
            }

            return Encoding.UTF8.GetBytes(csv.ToString());
        }
    }
}
