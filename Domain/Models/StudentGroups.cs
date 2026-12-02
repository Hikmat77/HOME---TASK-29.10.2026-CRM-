using Domain.Enum;

namespace Domain.Models;

public class StudentGroups
{
    public int StudentGroupId { get; set; }
    public int StudentId { get; set; }
    public int GroupId { get; set; }
    public StudentGroupStatus Status { get; set; }
    public bool IsActive { get; set; } = true;

    public Students Student { get; set; } = null!;
    public Groups Group { get; set; } = null!;
}