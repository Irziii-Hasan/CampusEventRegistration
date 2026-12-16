namespace CampusEventRegistration.Models
{
    public class EventRegistration
    {

        public int RegistrationId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Event { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int NumberOfParticipants { get; set; }
        public string ParticipationType { get; set; } = string.Empty;
        public string? AdditionalComments { get; set; }

    }
}
