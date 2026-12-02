using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateMentorDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string FullName {get; set;}=string.Empty;
    [Required, EmailAddress, StringLength(254)]
    public string Email {get; set;}=string.Empty;
    [Required, StringLength(50, MinimumLength = 1)]
    public string Phone {get; set;}=string.Empty;
    [Required, StringLength(200, MinimumLength = 1)]
    public string Specialization {get; set;}=string.Empty;
}
