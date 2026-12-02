using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateStudentDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Fullname {get; set;}=string.Empty;
    [Required, EmailAddress, StringLength(254)]
    public string Email {get; set;}=string.Empty;
    [Required, StringLength(50, MinimumLength = 1)]
    public string Phone {get; set;}=string.Empty;
    public DateOnly EnrollmentDate {get; set;}
}
