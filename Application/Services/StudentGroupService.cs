using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class StudentGroupService(IStudentGroupRepository repository) : IStudentGroupService
{
    public async Task<ApiResponse<bool>> AddStudentGroupAsync(CreateStudentGroupDto dto)
    {
        var added = await repository.AddStudentGroupAsync(new StudentGroups
        {
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Status = dto.Status
        });
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!")
            : ApiResponse<bool>.FailureResponse("Student or group does not exist or is inactive.", HttpStatusCode.BadRequest);
    }

    public async Task<ApiResponse<bool>> DeleteStudentGroupAsync(int studentGroupId) =>
        await repository.DeleteStudentGroupAsync(studentGroupId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Student-group membership not found.", HttpStatusCode.NotFound);

    public async Task<ApiResponse<bool>> DeactivateStudentGroupAsync(int studentGroupId) =>
        await repository.DeactivateStudentGroupAsync(studentGroupId)
            ? ApiResponse<bool>.SuccessResponse(true, "Membership deactivated.")
            : ApiResponse<bool>.FailureResponse("Membership not found or already inactive.", HttpStatusCode.NotFound);

    public async Task<ApiResponse<StudentGroupDto>> GetStudentGroupAsync(int studentGroupId)
    {
        var membership = await repository.GetStudentGroupAsync(studentGroupId);
        return membership is null
            ? ApiResponse<StudentGroupDto>.FailureResponse("Student-group membership not found.", HttpStatusCode.NotFound)
            : ApiResponse<StudentGroupDto>.SuccessResponse(ToDto(membership), "Student group with given id.");
    }

    public async Task<ApiResponse<PagedResponse<StudentGroupDto>>> GetAllStudentGroupsAsync(StudentGroupFilter filter)
    {
        var result = await repository.GetStudentGroupsAsync(filter);
        return ApiResponse<PagedResponse<StudentGroupDto>>.SuccessResponse(new PagedResponse<StudentGroupDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of student groups.");
    }

    public async Task<ApiResponse<bool>> UpdateStudentGroupAsync(int studentGroupId, UpdateStudentGroupDto dto)
    {
        if (await repository.GetStudentGroupAsync(studentGroupId) is null)
            return ApiResponse<bool>.FailureResponse("Student-group membership not found.", HttpStatusCode.NotFound);

        var membership = new StudentGroups
        {
            StudentGroupId = studentGroupId,
            StudentId = dto.StudentId,
            GroupId = dto.GroupId,
            Status = dto.Status
        };
        return await repository.UpdateStudentGroupAsync(membership)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Membership not found, or its student/group is invalid or inactive.", HttpStatusCode.BadRequest);
    }

    private static StudentGroupDto ToDto(StudentGroups membership) => new()
    {
        StudentGroupId = membership.StudentGroupId,
        StudentId = membership.StudentId,
        GroupId = membership.GroupId,
        Status = membership.Status,
        IsActive = membership.IsActive
    };
}
