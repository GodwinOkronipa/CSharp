using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data;

public class Teacher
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

    [Required(ErrorMessage = "Subject is required")]
    [MaxLength(50)]
    public string Subject { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";
}
