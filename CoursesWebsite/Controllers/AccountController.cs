using CoursesWebsite.Data;
using CoursesWebsite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursesWebsite.Controllers;

// Registration, login and logout, built on ASP.NET Core Identity.
// UserManager creates users and hashes passwords; SignInManager handles the login cookie.
public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ApplicationDbContext _context;

    public AccountController(UserManager<IdentityUser> userManager,
                             SignInManager<IdentityUser> signInManager,
                             ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
    }

    // Fill the profile page data: account info + enrolled courses.
    private async Task LoadProfileAsync(IdentityUser? user)
    {
        ViewBag.Email = user?.Email;
        ViewBag.Phone = user?.PhoneNumber;
        ViewBag.Roles = user == null
            ? new List<string>()
            : await _userManager.GetRolesAsync(user);
        // For the Admin profile: every published course + how many
        // users enrolled in it.
        ViewBag.CourseStats = await _context.Courses
            .OrderBy(c => c.Title)
            .Select(c => new CourseStat
            {
                CourseId = c.Id,
                Title = c.Title,
                Category = c.Category,
                EnrolledCount = _context.Enrollments.Count(e => e.CourseId == c.Id)
            })
            .ToListAsync();
        ViewBag.Enrollments = user == null
            ? new List<Enrollment>()
            : await _context.Enrollments
                .Where(e => e.UserId == user.Id)
                .Include(e => e.Course)
                .OrderByDescending(e => e.EnrolledAt)
                .ToListAsync();
    }

    // GET: /Account/Register
    public IActionResult Register()
    {
        return View();
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber)
                ? null
                : model.PhoneNumber.Trim()
        };
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            // Give the new account the role chosen on the Register form.
            // Only "Admin" and "User" exist, anything else falls back to "User".
            // Every new account starts as a normal User. Only an Admin can
            // promote someone later from the Users page.
            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(model);
    }

    // GET: /Account/Login
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid email or password.");
        return View(model);
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }

    // GET: /Account/ForgotPassword
    public IActionResult ForgotPassword()
    {
        return View();
    }

    // POST: /Account/ForgotPassword
    // The user enters an email or a phone number, and we send a 6-digit
    // verification code to the account email.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var identifier = model.Identifier.Trim();
        var user = await _userManager.FindByEmailAsync(identifier)
            ?? _userManager.Users.FirstOrDefault(u => u.PhoneNumber == identifier);
        if (user?.Email == null)
        {
            ModelState.AddModelError(string.Empty,
                "No account found with this email or phone number.");
            return View(model);
        }

        var code = Random.Shared.Next(100000, 1000000).ToString();
        HttpContext.Session.SetString("ResetEmail", user.Email);
        HttpContext.Session.SetString("ResetCode", code);
        HttpContext.Session.SetString("ResetCodeExpiry",
            DateTime.UtcNow.AddMinutes(10).ToString("O"));

        // In a real site this code is sent by email. CourseHub has no mail
        // server, so for the demo the code is shown on the next page.
        TempData["DemoCode"] = code;
        return RedirectToAction("VerifyCode");
    }

    // GET: /Account/VerifyCode
    public IActionResult VerifyCode()
    {
        if (HttpContext.Session.GetString("ResetEmail") == null)
        {
            return RedirectToAction("ForgotPassword");
        }
        ViewBag.DemoCode = TempData["DemoCode"];
        return View();
    }

    // POST: /Account/VerifyCode
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
    {
        var email = HttpContext.Session.GetString("ResetEmail");
        var code = HttpContext.Session.GetString("ResetCode");
        var expiryText = HttpContext.Session.GetString("ResetCodeExpiry");
        if (email == null || code == null)
        {
            return RedirectToAction("ForgotPassword");
        }
        if (!DateTime.TryParse(expiryText, out var expiry) || DateTime.UtcNow > expiry)
        {
            ModelState.AddModelError(string.Empty, "The code expired. Request a new one.");
            return View(model);
        }
        if (model.Code.Trim() != code)
        {
            ModelState.AddModelError(string.Empty, "Wrong code. Check it and try again.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return RedirectToAction("ForgotPassword");
        }
        HttpContext.Session.Remove("ResetCode");
        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return RedirectToAction("ResetPassword", new { email, token });
    }

    // GET: /Account/ResetPassword
    public IActionResult ResetPassword(string email, string token)
    {
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    // POST: /Account/ResetPassword
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Account not found.");
            return View(model);
        }

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        if (result.Succeeded)
        {
            HttpContext.Session.Remove("ResetEmail");
            return RedirectToAction("Login");
        }
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(model);
    }

    // GET: /Account/Profile
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        await LoadProfileAsync(user);
        return View(new ChangePasswordViewModel());
    }

    // POST: /Account/ChangePassword
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        await LoadProfileAsync(user);
        if (user == null || !ModelState.IsValid)
        {
            return View("Profile", model);
        }

        var result = await _userManager.ChangePasswordAsync(
            user, model.CurrentPassword, model.NewPassword);
        if (result.Succeeded)
        {
            await _signInManager.RefreshSignInAsync(user);
            ViewBag.Message = "Password changed successfully.";
            return View("Profile", new ChangePasswordViewModel());
        }
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View("Profile", model);
    }

    // Shown when a logged-in user tries to open an Admin-only page.
    public IActionResult AccessDenied()
    {
        return View();
    }
}
