namespace CoursesWebsite.Models;

// One row on the Admin profile: a published course and its enrollment count.
public class CourseStat
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
}
