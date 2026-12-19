namespace CampusEventRegistration.DTOs
{
    public class RegistrationExportDto
    {
        public int RegistrationId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public int NumberOfParticipants { get; set; }
        public string ParticipationType { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
    }
}