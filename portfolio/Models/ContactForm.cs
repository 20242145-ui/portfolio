
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(254)]
        public string SenderEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a subject.")]
        [StringLength(100, ErrorMessage = "The subject cannot exceed 100 characters.")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a message.")]
        [StringLength(3000, MinimumLength = 10,
            ErrorMessage = "Your message must be between 10 and 3000 characters.")]
        public string Message { get; set; } = string.Empty;
    }
}
