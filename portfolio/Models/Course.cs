
using System.ComponentModel.DataAnnotations;

namespace portfolio.Models;

public class Course
{
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Course code is required.")]
    [RegularExpression(@"^[A-Z0-9]+$",
        ErrorMessage = "Course code must contain uppercase letters and numbers only.")]
    public string CourseCode { get; set; } = "";

    [Required(ErrorMessage = "Course name is required.")]
    public string CourseName { get; set; } = "";

    public string? Description { get; set; }
}
