namespace Domain.Filters;

public class StudentFilter : PaginationParameters
{
    public string? Fullname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool? IsActive { get; set; }
}
