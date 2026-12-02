namespace Domain.Filters;

public class CourseFilter : PaginationParameters
{
    public string? Title { get; set; }
    public bool? IsActive { get; set; }
}
