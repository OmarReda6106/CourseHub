using CoursesWebsite.Data;
using CoursesWebsite.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesWebsite.Controllers;

public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CoursesController(ApplicationDbContext _context, IWebHostEnvironment environment)
    {
        this._context = _context;
        _environment = environment;
    }

    // Save an uploaded course image under wwwroot/images/courses and
    // return its web path. Returns null when no file was uploaded.
    private async Task<string?> SaveImageAsync(IFormFile? imageFile)
    {
        if (imageFile == null || imageFile.Length == 0)
        {
            return null;
        }
        // Only accept real image files.
        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".webp"))
        {
            return null;
        }
        var folder = Path.Combine(_environment.WebRootPath, "images", "courses");
        Directory.CreateDirectory(folder);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var filePath = Path.Combine(folder, fileName);
        await using var stream = new FileStream(filePath, FileMode.Create);
        await imageFile.CopyToAsync(stream);
        return "/images/courses/" + fileName;
    }

    [Authorize]
    public async Task<IActionResult> Index()
    {
        var courses = await _context.Courses
            .OrderBy(c => c.Title)
            .ToListAsync();

        return View(courses);
    }

    [Authorize]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .FirstOrDefaultAsync(m => m.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        ViewBag.IsEnrolled = await _context.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseId == course.Id);
        return View(course);
    }

    // POST: /Courses/Enroll/5 - enroll the current user in a course.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enroll(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null || !await _context.Courses.AnyAsync(c => c.Id == id))
        {
            return NotFound();
        }
        if (!await _context.Enrollments.AnyAsync(e => e.UserId == userId && e.CourseId == id))
        {
            _context.Enrollments.Add(new Enrollment { UserId = userId, CourseId = id });
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Details", new { id });
    }

    // POST: /Courses/Unenroll/5 - remove the current user from a course.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unenroll(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == id);
        if (enrollment != null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Details", new { id });
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Title,Description,Instructor,Category,Price,DurationHours,Level,ImageUrl")] Course course, IFormFile? imageFile)
    {
        if (ModelState.IsValid)
        {
            // An uploaded image wins over the ImageUrl text box.
            course.ImageUrl = await SaveImageAsync(imageFile) ?? course.ImageUrl;
            _context.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(course);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Instructor,Category,Price,DurationHours,Level,ImageUrl")] Course course, IFormFile? imageFile)
    {
        if (id != course.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Keep the current image unless a new file was uploaded.
            course.ImageUrl = await SaveImageAsync(imageFile) ?? course.ImageUrl;
            try
            {
                _context.Update(course);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CourseExists(course.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(course);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .FirstOrDefaultAsync(m => m.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CourseExists(int id)
    {
        return await _context.Courses.AnyAsync(e => e.Id == id);
    }
}
