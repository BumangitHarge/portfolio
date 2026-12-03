namespace portfolio.Models;

public class Project
{
    public long ProjectId { get; set; }

    public long CourseId { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? VideoUrl { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}