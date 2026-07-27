using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Grade level is required")]
    [MaxLength(20)]
    public string GradeLevel { get; set; } = "Grade 9";

    public DateTime EnrollmentDate { get; set; } = DateTime.Today;

    public string FullName => $"{FirstName} {LastName}";
}
