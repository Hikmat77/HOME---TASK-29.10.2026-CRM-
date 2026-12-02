namespace Domain.Filters;

public class MentorFilter : PaginationParameters
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Specialization { get; set; }
    public bool? IsActive { get; set; }
}
