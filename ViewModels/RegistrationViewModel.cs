
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusEventRegistration.ViewModels
{
    public class RegistrationViewModel
    {
        [Required(ErrorMessage = "Student name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "Contact number must contain exactly 11 digits.")]
        public string ContactNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select an event.")]
        public int EventId { get; set; }

        [Range(1, 5, ErrorMessage = "Participants must be between 1 and 5.")]
        public int NumberOfParticipants { get; set; }

        [Required(ErrorMessage = "Please select participation type.")]
        public string ParticipationType { get; set; } = string.Empty;

        public string? Comments { get; set; }

        public List<SelectListItem> Events { get; set; } = new List<SelectListItem>();
    }
}
