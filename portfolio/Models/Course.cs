using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required]
        [StringLength(20)]
        public string CourseCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}