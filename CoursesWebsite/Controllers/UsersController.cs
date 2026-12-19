using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoursesWebsite.Controllers;

// Admin-only page to see all accounts and manage their roles.
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public UsersController(UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: /Users
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var roles = new Dictionary<string, IList<string>>();
        foreach (var user in users)
        {
            roles[user.Id] = await _userManager.GetRolesAsync(user);
        }
        ViewBag.Roles = roles;
        return View(users);
    }

    // POST: /Users/ToggleRole - switch a user between Admin and User.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRole(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            // Never demote the last Admin, or nobody could manage the site.
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "This is the last Admin account and cannot be demoted.";
                return RedirectToAction(nameof(Index));
            }
            await _userManager.RemoveFromRoleAsync(user, "Admin");
            await _userManager.AddToRoleAsync(user, "User");
        }
        else
        {
            await _userManager.RemoveFromRoleAsync(user, "User");
            await _userManager.AddToRoleAsync(user, "Admin");
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Users/Delete - delete an account (never your own).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        if (user.Email == User.Identity?.Name)
        {
            TempData["Error"] = "You cannot delete your own account.";
            return RedirectToAction(nameof(Index));
        }
        // Never delete the last Admin account.
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "This is the last Admin account and cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }
        }
        await _userManager.DeleteAsync(user);
        return RedirectToAction(nameof(Index));
    }
}
