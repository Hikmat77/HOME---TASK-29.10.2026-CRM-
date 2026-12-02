using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Services;

public class CourseService(ICourseRepository repository) : ICourseService
{
    public async Task<ApiResponse<bool>> AddCourseAsync(CreateCourseDto dto)
    {
        await repository.AddCourseAsync(new Courses
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            DurationWeeks = dto.DurationWeeks
        });
        return ApiResponse<bool>.SuccessResponse(true, "Added!");
    }

    public async Task<ApiResponse<bool>> DeleteCourseAsync(int courseId) =>
        await repository.DeleteCourseAsync(courseId)
            ? ApiResponse<bool>.SuccessResponse(true, "Deleted!")
            : ApiResponse<bool>.FailureResponse("Course not found.", HttpStatusCode.NotFound);

    public async Task<ApiResponse<bool>> DeactivateCourseAsync(int courseId) =>
        await repository.DeactivateCourseAsync(courseId)
            ? ApiResponse<bool>.SuccessResponse(true, "Course deactivated.")
            : ApiResponse<bool>.FailureResponse("Course not found or already inactive.", HttpStatusCode.NotFound);

    public async Task<ApiResponse<CourseDto>> GetCourseAsync(int courseId)
    {
        var course = await repository.GetCourseAsync(courseId);
        return course is null
            ? ApiResponse<CourseDto>.FailureResponse("Course not found.", HttpStatusCode.NotFound)
            : ApiResponse<CourseDto>.SuccessResponse(ToCourseDto(course), "Course with given id.");
    }

    public async Task<ApiResponse<PagedResponse<CourseDto>>> GetAllCoursesAsync(CourseFilter filter)
    {
        var result = await repository.GetCoursesAsync(filter);
        return ApiResponse<PagedResponse<CourseDto>>.SuccessResponse(new PagedResponse<CourseDto>
        {
            Items = result.Items.Select(ToCourseDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
            TotalPages = result.TotalPages
        }, "List of courses.");
    }

    public async Task<ApiResponse<List<CourseWithStudentCount>>> GetStudentsPerCourseAsync()
    {
        var courses = await repository.GetStudentsPerCourseAsync();
        return ApiResponse<List<CourseWithStudentCount>>.SuccessResponse(courses.Select(ToCourseCount).ToList(), "Students per course.");
    }

    public async Task<ApiResponse<CourseWithStudentCount>> GetMostPopularCourseAsync()
    {
        var course = await repository.GetMostPopularCourseAsync();
        if (course is null || course.courseid == 0)
            return ApiResponse<CourseWithStudentCount>.FailureResponse("No courses found.", HttpStatusCode.NotFound);
        return ApiResponse<CourseWithStudentCount>.SuccessResponse(ToCourseCount(course), "Most popular course.");
    }

    public async Task<ApiResponse<List<CourseWithStudentCount>>> GetLeastPopularCoursesAsync()
    {
        var courses = await repository.GetLeastPopularCoursesAsync();
        return ApiResponse<List<CourseWithStudentCount>>.SuccessResponse(courses.Select(ToCourseCount).ToList(), "Least popular courses.");
    }

    public async Task<ApiResponse<List<CourseWithStudentCount>>> GetTopThreeCoursesAsync()
    {
        var courses = await repository.GetTopThreeCoursesAsync();
        return ApiResponse<List<CourseWithStudentCount>>.SuccessResponse(courses.Select(ToCourseCount).ToList(), "Top three courses.");
    }

    public async Task<ApiResponse<int>> GetTotalCoursesCountAsync() =>
        ApiResponse<int>.SuccessResponse(await repository.GetTotalCoursesCountAsync(), "Total courses.");

    public async Task<ApiResponse<bool>> UpdateCourseAsync(int courseId, UpdateCourseDto dto)
    {
        var course = new Courses
        {
            CourseId = courseId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            DurationWeeks = dto.DurationWeeks
        };
        return await repository.UpdateCourseAsync(course)
            ? ApiResponse<bool>.SuccessResponse(true, "Updated!")
            : ApiResponse<bool>.FailureResponse("Course not found.", HttpStatusCode.NotFound);
    }

    private static CourseDto ToCourseDto(Courses course) => new()
    {
        CourseId = course.CourseId,
        Title = course.Title,
        Description = course.Description,
        DurationWeeks = course.DurationWeeks,
        IsActive = course.IsActive
    };

    private static CourseWithStudentCount ToCourseCount(dynamic course) => new()
    {
        CourseId = course.courseid,
        Title = course.title,
        StudentCount = course.studentcount
    };
}
