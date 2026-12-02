using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class StudentService(IStudentRepository repository) : IStudentService
{
    public async Task<ApiResponse<bool>> AddStudentAsync(CreateStudentDto dto)
    {
        var student = new Students
        {
            Fullname = dto.Fullname.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            EnrollmentDate = dto.EnrollmentDate
        };
        await repository.AddStudentAsync(student);
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteStudentAsync(int studentId)
    {
        return await repository.DeleteStudentAsync(studentId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Student not found.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<bool>> DeactivateStudentAsync(int studentId)
    {
        return await repository.DeactivateStudentAsync(studentId)
            ? ApiResponse<bool>.SuccessResponse(true, "Student deactivated.")
            : ApiResponse<bool>.FailureResponse("Student not found or already inactive.", HttpStatusCode.NotFound);
    }

    public async Task<ApiResponse<StudentDto>> GetStudentAsync(int studentId)
    {
        var student = await repository.GetStudentAsync(studentId);
        return student is null
            ? ApiResponse<StudentDto>.FailureResponse("Student not found.", HttpStatusCode.NotFound)
            : ApiResponse<StudentDto>.SuccessResponse(ToStudentDto(student), "Student with given id.");
    }

    public async Task<ApiResponse<PagedResponse<StudentDto>>> GetAllStudentsAsync(StudentFilter filter)
    {
        var result = await repository.GetStudentsAsync(filter);
        return ApiResponse<PagedResponse<StudentDto>>.SuccessResponse(new PagedResponse<StudentDto>
        {
            Items = result.Items.Select(ToStudentDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of students.");
    }

    public async Task<ApiResponse<List<StudentWithGroup>>> GetStudentsWithGroupsAsync()
    {
        var students = await repository.GetStudentsWithGroupsAsync();
        var result = students.Select(x => new StudentWithGroup
        {
            StudentID = x.studentid,
            Fullname = x.fullname,
            GroupName = x.groupname
        }).ToList();
        return ApiResponse<List<StudentWithGroup>>.SuccessResponse(result, "Students with groups.");
    }

    public async Task<ApiResponse<List<StudentDto>>> GetStudentsWithoutGroupsAsync()
    {
        var students = await repository.GetStudentsWithoutGroupsAsync();
        return ApiResponse<List<StudentDto>>.SuccessResponse(students.Select(ToStudentDto).ToList(), "Students without groups.");
    }

    public async Task<ApiResponse<List<StudentDto>>> GetDroppedOutStudentsAsync()
    {
        var students = await repository.GetDroppedOutStudentsAsync();
        return ApiResponse<List<StudentDto>>.SuccessResponse(students.Select(ToStudentDto).ToList(), "Dropped out students.");
    }

    public async Task<ApiResponse<List<StudentDto>>> GetGraduatedStudentsAsync()
    {
        var students = await repository.GetGraduatedStudentsAsync();
        return ApiResponse<List<StudentDto>>.SuccessResponse(students.Select(ToStudentDto).ToList(), "Graduated students.");
    }

    public async Task<ApiResponse<bool>> UpdateStudentAsync(int studentId, UpdateStudentDto dto)
    {
        var student = new Students
        {
            StudentID = studentId,
            Fullname = dto.Fullname.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            EnrollmentDate = dto.EnrollmentDate
        };
        return await repository.UpdateStudentAsync(student)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Student not found.", HttpStatusCode.NotFound);
    }

    private static StudentDto ToStudentDto(Students student) => new()
    {
        StudentID = student.StudentID,
        Fullname = student.Fullname,
        Email = student.Email,
        Phone = student.Phone,
        EnrollmentDate = student.EnrollmentDate,
        IsActive = student.IsActive
    };
}
