using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistration.Models
{
    public class EventRegistration
    {
        [Key]
        public int RegistrationId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int NumberOfParticipants { get; set; }
        public string ParticipationType { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public string? Comments { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; } = null;

    }
}
