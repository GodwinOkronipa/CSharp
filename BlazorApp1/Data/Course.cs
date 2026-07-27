using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data;

public class Course
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Course name is required")]
    [MaxLength(100)]
    public string CourseName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course code is required")]
    [MaxLength(20)]
    public string CourseCode { get; set; } = string.Empty;

    public int? TeacherId { get; set; }

    [ForeignKey("TeacherId")]
    public Teacher? Teacher { get; set; }
}
