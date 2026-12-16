using System.ComponentModel.DataAnnotations;

namespace CampusEventRegistration.ViewModels
{
    public class RegistrationViewModel
    {
        [Required(ErrorMessage ="Student name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string EmailAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        public string ContactNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Please select an event.")]
        public string Event { get; set; } = string.Empty;

        [Required(ErrorMessage = "Registration date is required.")]
        [DataType(DataType.Date)]
        public DateTime? RegistrationDate { get; set; }

        [Range(1, 5, ErrorMessage = "Participants must be between 1 and 5.")]
        public int NumberOfParticipants { get; set; }

        [Required(ErrorMessage = "Please select participation type.")]
        public string ParticipationType { get; set; } = string.Empty;
        public string? AdditionalComments { get; set; }
    }
}
