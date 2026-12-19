using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistration.Models
{
    public class Event
    {
        public int EventId { get; set; }

        [Required]
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public int AvailableSeats { get; set; }
        public List<EventRegistration>  Registrations { get; set; } = new List<EventRegistration>();
    }
}
