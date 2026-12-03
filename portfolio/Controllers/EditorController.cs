
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using portfolio.Data;
using portfolio.Models;
using Npgsql;

namespace portfolio.Controllers;

[Authorize(Roles = "Owner")]
public class EditorController : Controller
{
    private readonly CourseRepository _courseRepository;
    private readonly ProjectRepository _projectRepository;
    private readonly ProjectImageRepository _imageRepository;
    private readonly ProjectManagementService _projectManagementService;

    public EditorController(
        CourseRepository courseRepository,
        ProjectRepository projectRepository,
        ProjectImageRepository imageRepository,
        ProjectManagementService projectManagementService)
    {
        _courseRepository = courseRepository;
        _projectRepository = projectRepository;
        _imageRepository = imageRepository;
        _projectManagementService = projectManagementService;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courseRepository.GetAllAsync();
        return View(courses);
    }

    // COURSE MANAGEMENT

    public async Task<IActionResult> Courses()
    {
        var courses = await _courseRepository.GetAllAsync();
        return View(courses);
    }

    public IActionResult CreateCourse()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCourse(Course course)
    {
        if (!ModelState.IsValid)
            return View(course);

        try
        {
            await _courseRepository.AddAsync(course);
            TempData["Success"] = "Course added successfully.";
            return RedirectToAction("Index", "Courses");
        }
        catch (PostgresException ex) when (
            ex.SqlState == "23505" ||
            ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                ex.SqlState == "23505"
                    ? "This course code already exists."
                    : "The course information does not meet the database rules.");

            return View(course);
        }
    }

    public async Task<IActionResult> EditCourse(long id)
    {
        var course = await _courseRepository.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCourse(Course course)
    {
        if (!ModelState.IsValid)
            return View(course);

        try
        {
            await _courseRepository.UpdateAsync(course);

            TempData["Success"] = "Course updated successfully.";
            return RedirectToAction("Index", "Courses");
        }
        catch (PostgresException ex) when (
            ex.SqlState == "23505" ||
            ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                ex.SqlState == "23505"
                    ? "This course code already exists."
                    : "The course information does not meet the database rules.");

            return View(course);
        }
    }

    public async Task<IActionResult> DeleteCourse(long id)
    {
        var course = await _courseRepository.GetByIdAsync(id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    [HttpPost, ActionName("DeleteCourse")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCourseConfirmed(long id)
    {
        try
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            await _courseRepository.DeleteAsync(id);

            TempData["Success"] = "Course deleted successfully.";
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            TempData["Error"] =
                "This course cannot be deleted because it is linked to an existing project.";
        }

        return RedirectToAction("Index", "Courses");
    }

    // PROJECT MANAGEMENT

    public async Task<IActionResult> Projects()
    {
        var projects = await _projectRepository.GetAllAsync();

        return View(projects);
    }

    public async Task<IActionResult> CreateProject()
    {
        await LoadCoursesAsync();

        return View(new ProjectFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProject(
        ProjectFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync();
            return View(model);
        }

        var imageUrls = GetImageUrls(model.ImageUrls);

        var project = new Project
        {
            CourseId = model.CourseId,
            ProjectName = model.ProjectName.Trim(),
            Description = model.Description,
            VideoUrl = model.VideoUrl
        };

        try
        {
            await _projectManagementService.AddProjectAsync(
                project,
                imageUrls);

            TempData["Success"] = "Project added successfully.";
            return RedirectToAction("Index", "Projects");
        }
        catch (PostgresException ex) when (
            ex.SqlState == "23503" ||
            ex.SqlState == "23505" ||
            ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                GetDatabaseErrorMessage(ex.SqlState));

            await LoadCoursesAsync();
            return View(model);
        }
    }

    public async Task<IActionResult> EditProject(long id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
            return NotFound();

        var images = await _imageRepository.GetByProjectIdAsync(id);

        var model = new ProjectFormViewModel
        {
            ProjectId = project.ProjectId,
            CourseId = project.CourseId,
            ProjectName = project.ProjectName,
            Description = project.Description,
            VideoUrl = project.VideoUrl,
            ImageUrls = string.Join(
                Environment.NewLine,
                images.Select(image => image.ImageUrl))
        };

        await LoadCoursesAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProject(
        ProjectFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCoursesAsync();
            return View(model);
        }

        var imageUrls = GetImageUrls(model.ImageUrls);

        var project = new Project
        {
            ProjectId = model.ProjectId,
            CourseId = model.CourseId,
            ProjectName = model.ProjectName.Trim(),
            Description = model.Description,
            VideoUrl = model.VideoUrl
        };

        try
        {
            await _projectManagementService.UpdateProjectAsync(
                project,
                imageUrls);

            TempData["Success"] = "Project updated successfully.";
            return RedirectToAction("Index", "Projects");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (PostgresException ex) when (
            ex.SqlState == "23503" ||
            ex.SqlState == "23505" ||
            ex.SqlState == "23514")
        {
            ModelState.AddModelError(
                string.Empty,
                GetDatabaseErrorMessage(ex.SqlState));

            await LoadCoursesAsync();
            return View(model);
        }
    }

    public async Task<IActionResult> DeleteProject(long id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
            return NotFound();

        return View(project);
    }

    [HttpPost, ActionName("DeleteProject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProjectConfirmed(long id)
    {
        var deleted = await _projectRepository.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        TempData["Success"] = "Project deleted successfully.";

        return RedirectToAction("Index", "Projects");
    }

    // HELPER METHODS

    private async Task LoadCoursesAsync()
    {
        var courses = await _courseRepository.GetAllAsync();

        ViewBag.Courses = new SelectList(
            courses,
            "CourseId",
            "CourseName");
    }

    private static List<string> GetImageUrls(string? imageUrls)
    {
        return (imageUrls ?? "")
            .Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries)
            .Select(url => url.Trim())
            .Where(url => !string.IsNullOrWhiteSpace(url))
            .ToList();
    }

    private static string GetDatabaseErrorMessage(string sqlState)
    {
        return sqlState switch
        {
            "23503" =>
                "The selected course does not exist. Please select a valid course.",

            "23505" =>
                "A duplicate image URL was detected. Please check your image URLs. No changes were saved.",

            "23514" =>
                "Some project information does not meet the database rules. Please check your entries.",

            _ =>
                "The project could not be saved."
        };
    }
}
