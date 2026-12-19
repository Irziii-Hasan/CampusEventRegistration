
using CampusEventRegistration.DTOs;
using CampusEventRegistration.Interfaces;
using CampusEventRegistration.Models;
using System.Text;
using System.Xml.Serialization;

namespace CampusEventRegistration.Exporters
{
    public class XmlRegistrationExporter : IRegistrationExporter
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

            XmlSerializer serializer = new XmlSerializer(typeof(List<RegistrationExportDto>));

            using MemoryStream memoryStream = new MemoryStream();

            serializer.Serialize(memoryStream, exportData);

            return memoryStream.ToArray();
        }
    }
}
