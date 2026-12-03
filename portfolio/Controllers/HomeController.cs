using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class HomeController : Controller
{
    private readonly CourseRepository _courseRepository;
    private readonly ProjectRepository _projectRepository;

    public HomeController(
        CourseRepository courseRepository,
        ProjectRepository projectRepository)
    {
        _courseRepository = courseRepository;
        _projectRepository = projectRepository;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Courses = await _courseRepository.GetAllAsync();
        ViewBag.Projects = await _projectRepository.GetAllAsync();

        return View();
    }
}