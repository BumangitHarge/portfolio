using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class ProjectsController : Controller
{
    private readonly ProjectRepository _projectRepository;
    private readonly ProjectImageRepository _projectImageRepository;

    public ProjectsController(
        ProjectRepository projectRepository,
        ProjectImageRepository projectImageRepository)
    {
        _projectRepository = projectRepository;
        _projectImageRepository = projectImageRepository;
    }

    public async Task<IActionResult> Index()
    {
        var projects = await _projectRepository.GetAllAsync();

        var projectImages = new Dictionary<long, List<string>>();

        foreach (var project in projects)
        {
            var images = await _projectImageRepository
                .GetByProjectIdAsync(project.ProjectId);

            projectImages[project.ProjectId] = images
                .Select(image => image.ImageUrl)
                .ToList();
        }

        ViewBag.ProjectImages = projectImages;

        return View(projects);
    }
}