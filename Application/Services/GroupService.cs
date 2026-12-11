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

public class GroupService(IGroupRepository repository, IMemoryCache memoryCache) : IGroupService
{
    private readonly IMemoryCache _cache = memoryCache;
    public async Task<ApiResponse<bool>> AddGroupAsync(CreateGroupDto dto)
    {
        var added = await repository.AddGroupAsync(new Groups
        {
            GroupName = dto.GroupName.Trim(),
            CourseId = dto.CourseId,
            MentorId = dto.MentorId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        });
        _cache.Remove(CacheKeys.Version);
        return added
            ? ApiResponse<bool>.SuccessResponse(true, "Added!")
            : ApiResponse<bool>.FailureResponse("Course or mentor does not exist or is inactive.", HttpStatusCode.BadRequest);
    }

    public async Task<ApiResponse<bool>> DeleteGroupAsync(int groupId)
    {
        var result = await repository.DeleteGroupAsync(groupId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Group not found.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    public async Task<ApiResponse<bool>> DeactivateGroupAsync(int groupId)
    {
        var result = await repository.DeactivateGroupAsync(groupId)
            ? ApiResponse<bool>.SuccessResponse(true, "Group deactivated.")
            : ApiResponse<bool>.FailureResponse("Group not found or already inactive.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    public async Task<ApiResponse<GroupDto>> GetGroupAsync(int groupId)
    {
        var group = await repository.GetGroupAsync(groupId);
        return group is null
            ? ApiResponse<GroupDto>.FailureResponse("Group not found.", HttpStatusCode.NotFound)
            : ApiResponse<GroupDto>.SuccessResponse(ToGroupDto(group), "Group with given id.");
    }

    public async Task<ApiResponse<PagedResponse<GroupDto>>> GetAllGroupsAsync(GroupFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"group:getallgroups:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var result = await repository.GetGroupsAsync(filter);
            return ApiResponse<PagedResponse<GroupDto>>.SuccessResponse(new PagedResponse<GroupDto>
            {
                Items = result.Items.Select(ToGroupDto).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            }, "List of groups.");
        }))!;
    }

    public async Task<ApiResponse<List<GroupWithStudentCount>>> GetStudentsPerGroupAsync()
    {
        var groups = await repository.GetStudentsPerGroupAsync();
        return ApiResponse<List<GroupWithStudentCount>>.SuccessResponse(groups.Select(x => new GroupWithStudentCount
        {
            GroupId = x.groupid,
            GroupName = x.groupname,
            StudentCount = x.studentcount
        }).ToList(), "Students per group.");
    }

    public async Task<ApiResponse<List<GroupDto>>> GetEmptyGroupsAsync()
    {
        var groups = await repository.GetEmptyGroupsAsync();
        return ApiResponse<List<GroupDto>>.SuccessResponse(groups.Select(ToGroupDto).ToList(), "Empty groups.");
    }

    public async Task<ApiResponse<int>> GetTotalGroupsCountAsync() =>
        ApiResponse<int>.SuccessResponse(await repository.GetTotalGroupsCountAsync(), "Total groups.");

    public async Task<ApiResponse<List<DateTime>>> GetAllStartDatesAsync() =>
        ApiResponse<List<DateTime>>.SuccessResponse(await repository.GetAllStartDatesAsync(), "List of start dates.");

    public async Task<ApiResponse<bool>> UpdateGroupAsync(int groupId, UpdateGroupDto dto)
    {
        if (await repository.GetGroupAsync(groupId) is null)
            return ApiResponse<bool>.FailureResponse("Group not found.", HttpStatusCode.NotFound);

        var group = new Groups
        {
            GroupId = groupId,
            GroupName = dto.GroupName.Trim(),
            CourseId = dto.CourseId,
            MentorId = dto.MentorId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate
        };
        var result = await repository.UpdateGroupAsync(group)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Group not found, or its course/mentor is invalid or inactive.", HttpStatusCode.BadRequest);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    private static GroupDto ToGroupDto(Groups group) => new()
    {
        GroupId = group.GroupId,
        GroupName = group.GroupName,
        CourseId = group.CourseId,
        MentorId = group.MentorId,
        StartDate = group.StartDate,
        EndDate = group.EndDate,
        IsActive = group.IsActive
    };
}
