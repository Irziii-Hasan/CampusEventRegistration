using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistration.ViewModels
{
    public class EventViewModel
    {
        public int EventId { get; set; }

        [Required(ErrorMessage = "Event name is required.")]
        public string EventName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required.")]
        public DateTime EventDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Venue is required.")]
        public string Venue { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Available seats must be at least 1.")]
        public int AvailableSeats { get; set; }
    }
}