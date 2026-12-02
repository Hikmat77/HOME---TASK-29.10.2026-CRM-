using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateCourseDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title {get; set;}=string.Empty;
    [Required, StringLength(2000)]
    public string Description {get; set;}=string.Empty;
    [Range(1, 520)]
    public int DurationWeeks {get; set;}
}
