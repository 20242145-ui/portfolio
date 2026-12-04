
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class ProjectImage
    {
        public int ImageId { get; set; }

        [Required(ErrorMessage = "Project ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid project ID.")]
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Image URL is required.")]
        [Url(ErrorMessage = "Please enter a valid image URL.")]
        [RegularExpression(
            @"^https?://\S+$",
            ErrorMessage = "Image URL must begin with http:// or https://.")]
        public string ImageUrl { get; set; } = string.Empty;
    }
}
