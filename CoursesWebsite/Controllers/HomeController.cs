using System.Diagnostics;
using CoursesWebsite.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoursesWebsite.Models;

namespace CoursesWebsite.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Homepage is shown after login, tailored to the user's role in the view.
    [Authorize]
    public async Task<IActionResult> Index()
    {
        ViewBag.TotalCourses = await _context.Courses.CountAsync();
        ViewBag.FeaturedCourses = await _context.Courses
            .OrderByDescending(c => c.Id)
            .Take(3)
            .ToListAsync();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
