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
public class StudentGroupsController(IStudentGroupService service, ILogger<StudentGroupsController> logger)
    : WebApi.Controllers.ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddStudentGroup(CreateStudentGroupDto dto)
    {
        logger.LogInformation("POST api/StudentGroups {date}", DateTime.UtcNow);
        return Respond(await service.AddStudentGroupAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudentGroup(int id, UpdateStudentGroupDto dto)
    {
        logger.LogInformation("PUT api/StudentGroups/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateStudentGroupAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteStudentGroup(int id)
    {
        logger.LogInformation("DELETE api/StudentGroups?id={id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteStudentGroupAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateStudentGroup(int id)
    {
        logger.LogInformation("PATCH api/StudentGroups/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateStudentGroupAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetStudentGroup(int id)
    {
        logger.LogInformation("GET api/StudentGroups/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetStudentGroupAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetStudentGroups([FromQuery] StudentGroupFilter filter)
    {
        logger.LogInformation("GET api/StudentGroups {date}", DateTime.UtcNow);
        return Respond(await service.GetAllStudentGroupsAsync(filter));
    }
}
