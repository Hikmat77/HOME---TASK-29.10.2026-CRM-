using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.DTOs;

public class CreateStudentGroupDto
{
    [Range(1, int.MaxValue)]
    public int StudentId {get; set;}
    [Range(1, int.MaxValue)]
    public int GroupId {get; set;}
    [EnumDataType(typeof(StudentGroupStatus))]
    public StudentGroupStatus Status {get; set;}
}
