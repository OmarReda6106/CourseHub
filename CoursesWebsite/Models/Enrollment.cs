namespace CoursesWebsite.Models;

// One row = one user enrolled in one course.
public class Enrollment
{
    public int Id { get; set; }

    // The Identity user id (from AspNetUsers).
    public string UserId { get; set; } = string.Empty;

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
