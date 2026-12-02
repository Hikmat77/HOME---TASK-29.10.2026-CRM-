using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CreateGroupDto : IValidatableObject
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string GroupName {get; set;}=string.Empty;
    [Range(1, int.MaxValue)]
    public int CourseId {get; set;}
    [Range(1, int.MaxValue)]
    public int MentorId {get; set;}
    public DateOnly StartDate {get; set;}
    public DateOnly EndDate {get; set;}

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < StartDate)
            yield return new ValidationResult("EndDate must be on or after StartDate.", [nameof(EndDate)]);
    }
}
