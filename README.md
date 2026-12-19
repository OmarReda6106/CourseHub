# CourseHub — Courses Website

Web Design course project: a minimal ASP.NET Core MVC (.NET 8) website for browsing
and managing courses, with ASP.NET Core Identity, two roles, and JavaScript interactivity.

## How to run

Option 1 — Visual Studio: open `CoursesWebsite.sln`, press F5 (or the green Run button).

Option 2 — Command line (needs .NET 8 SDK):

```
cd CoursesWebsite
dotnet run
```

Then open the URL shown in the console (for example http://localhost:5165).

The SQL Server database (`CourseHubDb`) is created automatically on first run
(EF Core migrations run at startup), together with the roles, the Admin account,
and 6 sample courses. SQL Server (Developer or Express) must be installed and
running; inspect the data in SSMS.

## Accounts

- **Admin (seeded):** `admin@courses.com` / `Admin@123` — full CRUD on courses.
- **User:** register a new account from the Register page. Every new registration
  gets the **User** role automatically and can only view courses.

## What the project contains (brief requirements)

- **Login / Registration** built on ASP.NET Core Identity
  (`Controllers/AccountController.cs`, password hashing and cookies handled by Identity).
- **Roles:** `Admin` (create, read, update, delete) and `User` (view only).
  One Admin account is seeded in `Data/SeedData.cs`; new registrations get `User`.
- **Server-side protection:** `[Authorize]` on view pages,
  `[Authorize(Roles = "Admin")]` on Create/Edit/Delete actions.
  Buttons are also hidden from non-admins with `User.IsInRole("Admin")` in the views.
- **Homepage after login**, tailored to the role: Admin sees a dashboard with
  statistics and shortcuts; User sees a welcome section. Both see featured courses.
- **CRUD** on the `Course` entity (`Controllers/CoursesController.cs` + `Views/Courses/`).
- **JavaScript interactivity** (`wwwroot/js/courses.js`), four features:
  1. Live search on the courses page (filters cards as you type, no page refresh).
  2. Category filter dropdown that works together with the search.
  3. Delete confirmation dialog showing the course title.
  4. Form validation on Create/Edit with inline error messages.
- **Forgot password:** enter email or phone number, receive a 6-digit
  verification code (shown on the page in demo mode, since there is no mail
  server), then set a new password.
- **Profile page** with change password, and an **Admin Users page** to
  promote/demote/delete accounts.
- **Course image upload** from the device (image files only) or by URL.
- **Consistent styling:** Bootstrap 5 + custom CSS in `wwwroot/css/site.css`,
  shared layout in `Views/Shared/_Layout.cshtml`.

## Project structure

- `Program.cs` — services, Identity + roles setup, authentication/authorization pipeline.
- `Data/ApplicationDbContext.cs` — database context (Identity tables + Courses).
- `Data/SeedData.cs` — creates roles, Admin account, sample courses at startup.
- `Data/Migrations/` — EF Core migrations (Identity schema + Courses table).
- `Models/Course.cs` — the course entity with validation attributes.
- `Models/AccountViewModels.cs` — Register/Login form models.
- `Controllers/AccountController.cs` — Register, Login, Logout, Forgot/Reset
  password with verification code, Profile, AccessDenied.
- `Controllers/UsersController.cs` — Admin-only user management.
- `Controllers/CoursesController.cs` — course CRUD with role protection.
- `Controllers/HomeController.cs` — homepage data (total + featured courses).
- `Views/` — Razor views (Home, Courses, Account, Shared layout).
- `wwwroot/js/courses.js` — JavaScript features.
- `wwwroot/css/site.css` — site styles.

## Database

SQL Server via Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`).
Connection string is in `appsettings.json`:
`Server=.\SQLEXPRESS;Database=CourseHubDb;Trusted_Connection=True;TrustServerCertificate=True;`
(`.\SQLEXPRESS` is SQL Server Express; use `Server=.` for the default instance.)
To reset everything, stop the site, delete the `CourseHubDb` database in SSMS,
and run again — roles, Admin, and sample courses are recreated.
