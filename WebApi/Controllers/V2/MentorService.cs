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
public class MentorsController(IMentorService service, ILogger<MentorsController> logger)
    : WebApi.Controllers.ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddMentor(CreateMentorDto dto)
    {
        logger.LogInformation("POST api/Mentors {date}", DateTime.UtcNow);
        return Respond(await service.AddMentorAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateMentor(int id, UpdateMentorDto dto)
    {
        logger.LogInformation("PUT api/Mentors/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateMentorAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteMentor(int id)
    {
        logger.LogInformation("DELETE api/Mentors?id={id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteMentorAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateMentor(int id)
    {
        logger.LogInformation("PATCH api/Mentors/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateMentorAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetMentor(int id)
    {
        logger.LogInformation("GET api/Mentors/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetMentorAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetMentors([FromQuery] MentorFilter filter)
    {
        logger.LogInformation("GET api/Mentors {date}", DateTime.UtcNow);
        return Respond(await service.GetAllMentorsAsync(filter));
    }

    [HttpGet("with-most-students")]
    public async Task<IActionResult> GetMentorWithMostStudents()
    {
        logger.LogInformation("GET api/Mentors/with-most-students {date}", DateTime.UtcNow);
        return Respond(await service.GetMentorWithMostStudentsAsync());
    }

    [HttpGet("with-multiple-courses")]
    public async Task<IActionResult> GetMentorsWithMultipleCourses()
    {
        logger.LogInformation("GET api/Mentors/with-multiple-courses {date}", DateTime.UtcNow);
        return Respond(await service.GetMentorsWithMultipleCoursesAsync());
    }

    [HttpGet("total-count")]
    public async Task<IActionResult> GetTotalMentorsCount()
    {
        logger.LogInformation("GET api/Mentors/total-count {date}", DateTime.UtcNow);
        return Respond(await service.GetTotalMentorsCountAsync());
    }
}
