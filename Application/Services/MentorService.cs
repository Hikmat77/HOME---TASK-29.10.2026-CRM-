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

public class MentorService(IMentorRepository repository, IMemoryCache memoryCache) : IMentorService
{
    private readonly IMemoryCache _cache = memoryCache;
    public async Task<ApiResponse<bool>> AddMentorAsync(CreateMentorDto dto)
    {
        await repository.AddMentorAsync(new Mentors
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            Specialization = dto.Specialization.Trim()
        });
        _cache.Remove(CacheKeys.Version);
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteMentorAsync(int mentorId)
    {
        var result = await repository.DeleteMentorAsync(mentorId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Mentor not found.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    public async Task<ApiResponse<bool>> DeactivateMentorAsync(int mentorId)
    {
        var result = await repository.DeactivateMentorAsync(mentorId)
            ? ApiResponse<bool>.SuccessResponse(true, "Mentor deactivated.")
            : ApiResponse<bool>.FailureResponse("Mentor not found or already inactive.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    public async Task<ApiResponse<MentorDto>> GetMentorAsync(int mentorId)
    {
        var mentor = await repository.GetMentorAsync(mentorId);
        return mentor is null
            ? ApiResponse<MentorDto>.FailureResponse("Mentor not found.", HttpStatusCode.NotFound)
            : ApiResponse<MentorDto>.SuccessResponse(ToMentorDto(mentor), "Mentor with given id.");
    }

    public async Task<ApiResponse<PagedResponse<MentorDto>>> GetAllMentorsAsync(MentorFilter filter)
    {
        var version = _cache.GetOrCreate(CacheKeys.Version, _ => Guid.NewGuid());
        var cacheKey = $"mentor:getallmentors:{version}:" + JsonSerializer.Serialize(new { filter });

        return (await _cache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.SlidingExpiration = TimeSpan.FromMinutes(2);
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

            var result = await repository.GetMentorsAsync(filter);
            return ApiResponse<PagedResponse<MentorDto>>.SuccessResponse(new PagedResponse<MentorDto>
            {
                Items = result.Items.Select(ToMentorDto).ToList(),
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            }, "List of mentors.");
        }))!;
    }

    public async Task<ApiResponse<dynamic>> GetMentorWithMostStudentsAsync()
    {
        object? result = await repository.GetMentorWithMostStudentsAsync();
        return result is null
            ? ApiResponse<dynamic>.FailureResponse("No mentors found.", HttpStatusCode.NotFound)
            : ApiResponse<dynamic>.SuccessResponse(result, "Mentor with most students.");
    }

    public async Task<ApiResponse<List<dynamic>>> GetMentorsWithMultipleCoursesAsync() =>
        ApiResponse<List<dynamic>>.SuccessResponse(await repository.GetMentorsWithMultipleCoursesAsync(), "Mentors with multiple courses.");

    public async Task<ApiResponse<int>> GetTotalMentorsCountAsync() =>
        ApiResponse<int>.SuccessResponse(await repository.GetTotalMentorsCountAsync(), "Total mentors.");

    public async Task<ApiResponse<bool>> UpdateMentorAsync(int mentorId, UpdateMentorDto dto)
    {
        var mentor = new Mentors
        {
            MentorId = mentorId,
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Phone = dto.Phone.Trim(),
            Specialization = dto.Specialization.Trim()
        };
        var result = await repository.UpdateMentorAsync(mentor)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Mentor not found.", HttpStatusCode.NotFound);
        _cache.Remove(CacheKeys.Version);
        return result;
    }

    private static MentorDto ToMentorDto(Mentors mentor) => new()
    {
        MentorId = mentor.MentorId,
        FullName = mentor.FullName,
        Email = mentor.Email,
        Phone = mentor.Phone,
        Specialization = mentor.Specialization,
        IsActive = mentor.IsActive
    };
}
