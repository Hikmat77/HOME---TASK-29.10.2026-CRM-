namespace Domain.Models;

public class Mentors
{
    public int MentorId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public List<Groups> Groups { get; set; } = [];
}