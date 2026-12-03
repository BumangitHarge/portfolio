using Microsoft.AspNetCore.Mvc;
using portfolio.Data;

namespace portfolio.Controllers;

public class CoursesController : Controller
{
    private readonly CourseRepository _courseRepository;

    public CoursesController(CourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<IActionResult> Index()
    {
        var courses = await _courseRepository.GetAllAsync();

        return View(courses);
    }
}