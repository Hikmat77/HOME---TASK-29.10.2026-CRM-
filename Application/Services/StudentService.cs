using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class StudentService(IStudentRepository repository, IMemoryCache memoryCache) : IStudentService
{
    private readonly IMemoryCache _cache = memoryCache;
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
        _cache.Remove(CacheKeys.Version);
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteStudentAsync(int studentId)
    {
        var result = await repository.DeleteStudentAsync(studentId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Student not found.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    public async Task<ApiResponse<bool>> DeactivateStudentAsync(int studentId)
    {
        var result = await repository.DeactivateStudentAsync(studentId)
            ? ApiResponse<bool>.SuccessResponse(true, "Student deactivated.")
            : ApiResponse<bool>.FailureResponse("Student not found or already inactive.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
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
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"student:getallstudents:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var result = await repository.GetStudentsAsync(filter);
            return ApiResponse<PagedResponse<StudentDto>>.SuccessResponse(new PagedResponse<StudentDto>
            {
                Items = result.Items.Select(ToStudentDto).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            }, "List of students.");
        }))!;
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
        var result = await repository.UpdateStudentAsync(student)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Student not found.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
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
