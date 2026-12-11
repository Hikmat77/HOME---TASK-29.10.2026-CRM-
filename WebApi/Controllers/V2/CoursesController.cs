using Asp.Versioning;
using WebApi.Controllers;
using Application.DTOs;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class CoursesController(ICourseService service, ILogger<CoursesController> logger)
    : WebApi.Controllers.ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddCourse(CreateCourseDto dto)
    {
        logger.LogInformation("POST api/Courses {date}", DateTime.UtcNow);
        return Respond(await service.AddCourseAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(int id, UpdateCourseDto dto)
    {
        logger.LogInformation("PUT api/Courses/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateCourseAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        logger.LogInformation("DELETE api/Courses?id={id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteCourseAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateCourse(int id)
    {
        logger.LogInformation("PATCH api/Courses/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateCourseAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetCourse(int id)
    {
        logger.LogInformation("GET api/Courses/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetCourseAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] CourseFilter filter)
    {
        logger.LogInformation("GET api/Courses {date}", DateTime.UtcNow);
        return Respond(await service.GetAllCoursesAsync(filter));
    }

    [HttpGet("students-per-course")]
    public async Task<IActionResult> GetStudentsPerCourse()
    {
        logger.LogInformation("GET api/Courses/students-per-course {date}", DateTime.UtcNow);
        return Respond(await service.GetStudentsPerCourseAsync());
    }

    [HttpGet("most-popular")]
    public async Task<IActionResult> GetMostPopularCourse()
    {
        logger.LogInformation("GET api/Courses/most-popular {date}", DateTime.UtcNow);
        return Respond(await service.GetMostPopularCourseAsync());
    }

    [HttpGet("least-popular")]
    public async Task<IActionResult> GetLeastPopularCourses()
    {
        logger.LogInformation("GET api/Courses/least-popular {date}", DateTime.UtcNow);
        return Respond(await service.GetLeastPopularCoursesAsync());
    }

    [HttpGet("top-three")]
    public async Task<IActionResult> GetTopThreeCourses()
    {
        logger.LogInformation("GET api/Courses/top-three {date}", DateTime.UtcNow);
        return Respond(await service.GetTopThreeCoursesAsync());
    }

    [HttpGet("total-count")]
    public async Task<IActionResult> GetTotalCoursesCount()
    {
        logger.LogInformation("GET api/Courses/total-count {date}", DateTime.UtcNow);
        return Respond(await service.GetTotalCoursesCountAsync());
    }
}
