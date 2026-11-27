using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models;

// Student model - one record per student.
// Data Annotations provide automatic model validation in API controllers.
public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Name must be between 3 and 50 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enrolment number is required.")]
    [StringLength(12, MinimumLength = 5,
        ErrorMessage = "Enrolment number must be between 5 and 12 characters.")]
    public string EnrolmentNo { get; set; } = "";

    [Required(ErrorMessage = "Branch is required.")]
    [StringLength(50)]
    public string Branch { get; set; } = "";

    [Required(ErrorMessage = "Semester is required.")]
    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = "";
}
