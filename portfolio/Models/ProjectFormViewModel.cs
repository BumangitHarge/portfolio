
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class ProjectFormViewModel
{
    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Please select a course.")]
    [Range(1, long.MaxValue, ErrorMessage = "Please select a valid course.")]
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Project name is required.")]
    [StringLength(150, ErrorMessage = "Project name cannot exceed 150 characters.")]
    public string ProjectName { get; set; } = "";

    public string? Description { get; set; }

    [RegularExpression(
        @"^$|^https?://.+$",
        ErrorMessage = "Video URL must begin with http:// or https://.")]
    public string? VideoUrl { get; set; }

    [ImageUrlsValidation(ErrorMessage = "Please enter valid image URLs, one per line.")]
    public string ImageUrls { get; set; } = "";
}
