using CoursesWebsite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoursesWebsite.Data;

// Runs once at startup: creates the roles, the seeded Admin account,
// and a few sample courses so the site is not empty on first run.
public static class SeedData
{
    public const string AdminEmail = "admin@courses.com";
    public const string AdminPassword = "Admin@123";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Apply migrations (creates the database file and tables if needed).
        await context.Database.MigrateAsync();

        // 1) Create the two roles if they do not exist yet.
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2) Seed one Admin account.
        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, AdminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // 3) Seed sample courses (only the first time).
        if (!await context.Courses.AnyAsync())
        {
            context.Courses.AddRange(
                new Course { Title = "ASP.NET Core MVC from Zero", Description = "Build complete web applications with ASP.NET Core MVC, Entity Framework Core and Identity.", Instructor = "Ahmed Samy", Category = "Web Development", Price = 499, DurationHours = 24, Level = "Beginner" },
                new Course { Title = "JavaScript Essentials", Description = "Variables, functions, DOM manipulation and interactive pages with plain JavaScript.", Instructor = "Sara Adel", Category = "Web Development", Price = 299, DurationHours = 14, Level = "Beginner" },
                new Course { Title = "Python for Data Analysis", Description = "Pandas, NumPy and data visualization for beginners who want to work with data.", Instructor = "Omar Reda", Category = "Data Science", Price = 399, DurationHours = 18, Level = "Intermediate" },
                new Course { Title = "Machine Learning Basics", Description = "Regression, classification and clustering explained with simple practical examples.", Instructor = "Mona Khalil", Category = "Data Science", Price = 599, DurationHours = 30, Level = "Intermediate" },
                new Course { Title = "UI Design with Figma", Description = "Design modern interfaces, wireframes and prototypes using Figma.", Instructor = "Nour El Din", Category = "Design", Price = 249, DurationHours = 10, Level = "Beginner" },
                new Course { Title = "Advanced C# and LINQ", Description = "Deep dive into C# language features, LINQ queries and clean code practices.", Instructor = "Ahmed Samy", Category = "Programming", Price = 449, DurationHours = 20, Level = "Advanced" }
            );
            await context.SaveChangesAsync();
        }
    }
}
