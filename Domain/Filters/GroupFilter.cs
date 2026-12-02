namespace Domain.Filters;

public class GroupFilter : PaginationParameters
{
    public string? GroupName { get; set; }
    public int? CourseId { get; set; }
    public int? MentorId { get; set; }
    public bool? IsActive { get; set; }
}
