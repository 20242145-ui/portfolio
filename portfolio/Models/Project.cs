
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Please select a course.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid course.")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Project title is required.")]
        [StringLength(150, ErrorMessage = "Project title cannot exceed 150 characters.")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Please select a category.")]
        [RegularExpression(
            "^(Course Project|Portfolio|Activities)$",
            ErrorMessage = "Please select a valid project category.")]
        public string Category { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please enter a valid project URL.")]
        [RegularExpression(
            @"^https?://\S+$",
            ErrorMessage = "Project URL must begin with http:// or https://.")]
        public string? ProjectUrl { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CourseCode { get; set; }

        public string? CourseName { get; set; }
    }
}
