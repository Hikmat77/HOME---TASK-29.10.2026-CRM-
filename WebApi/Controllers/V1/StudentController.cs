using Asp.Versioning;
using WebApi.Controllers;
using Application.DTOs;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/[controller]")]
public class StudentsController(IStudentService service, ILogger<StudentsController> logger)
    : WebApi.Controllers.ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddStudent(CreateStudentDto dto)
    {
        logger.LogInformation("POST api/Students {date}", DateTime.UtcNow);
        return Respond(await service.AddStudentAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
    {
        logger.LogInformation("PUT api/Students/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateStudentAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        logger.LogInformation("DELETE api/Students?id={id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteStudentAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateStudent(int id)
    {
        logger.LogInformation("PATCH api/Students/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateStudentAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStudent(int id)
    {
        logger.LogInformation("GET api/Students/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetStudentAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents([FromQuery] StudentFilter filter)
    {
        logger.LogInformation("GET api/Students {date}", DateTime.UtcNow);
        return Respond(await service.GetAllStudentsAsync(filter));
    }

    [HttpGet("students-with-groups")]
    public async Task<IActionResult> GetStudentsWithGroups()
    {
        logger.LogInformation("GET api/Students/students-with-groups {date}", DateTime.UtcNow);
        return Respond(await service.GetStudentsWithGroupsAsync());
    }

    [HttpGet("students-without-groups")]
    public async Task<IActionResult> GetStudentsWithoutGroups()
    {
        logger.LogInformation("GET api/Students/students-without-groups {date}", DateTime.UtcNow);
        return Respond(await service.GetStudentsWithoutGroupsAsync());
    }

    [HttpGet("dropped-out")]
    public async Task<IActionResult> GetDroppedOutStudents()
    {
        logger.LogInformation("GET api/Students/dropped-out {date}", DateTime.UtcNow);
        return Respond(await service.GetDroppedOutStudentsAsync());
    }

    [HttpGet("graduated")]
    public async Task<IActionResult> GetGraduatedStudents()
    {
        logger.LogInformation("GET api/Students/graduated {date}", DateTime.UtcNow);
        return Respond(await service.GetGraduatedStudentsAsync());
    }
}
