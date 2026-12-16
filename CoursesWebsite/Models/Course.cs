using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoursesWebsite.Models;

// One course shown on the website. This is the entity we do CRUD on.
public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Course title is required")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Instructor name is required")]
    [StringLength(50)]
    public string Instructor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "Price must be 0 or more")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Range(1, 500, ErrorMessage = "Duration must be between 1 and 500 hours")]
    [Display(Name = "Duration (hours)")]
    public int DurationHours { get; set; }

    // Beginner / Intermediate / Advanced
    [Required]
    public string Level { get; set; } = "Beginner";

    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }
}
