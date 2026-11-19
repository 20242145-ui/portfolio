using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        public string? ProjectUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CourseCode { get; set; }

        public string? CourseName { get; set; }
    }
}