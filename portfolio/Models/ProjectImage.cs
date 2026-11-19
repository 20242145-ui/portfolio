using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class ProjectImage
    {
        public int ImageId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        [Required]
        [Url]
        public string ImageUrl { get; set; } = string.Empty;
    }
}