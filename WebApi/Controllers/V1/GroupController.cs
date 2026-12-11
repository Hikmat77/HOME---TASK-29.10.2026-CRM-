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
public class GroupsController(IGroupService service, ILogger<GroupsController> logger)
    : WebApi.Controllers.ApiControllerBase
{
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> AddGroup(CreateGroupDto dto)
    {
        logger.LogInformation("POST api/Groups {date}", DateTime.UtcNow);
        return Respond(await service.AddGroupAsync(dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateGroup(int id, UpdateGroupDto dto)
    {
        logger.LogInformation("PUT api/Groups/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.UpdateGroupAsync(id, dto));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        logger.LogInformation("DELETE api/Groups?id={id} {date}", id, DateTime.UtcNow);
        return Respond(await service.DeleteGroupAsync(id));
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> DeactivateGroup(int id)
    {
        logger.LogInformation("PATCH api/Groups/{id}/deactivate {date}", id, DateTime.UtcNow);
        return Respond(await service.DeactivateGroupAsync(id));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetGroup(int id)
    {
        logger.LogInformation("GET api/Groups/{id} {date}", id, DateTime.UtcNow);
        return Respond(await service.GetGroupAsync(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetGroups([FromQuery] GroupFilter filter)
    {
        logger.LogInformation("GET api/Groups {date}", DateTime.UtcNow);
        return Respond(await service.GetAllGroupsAsync(filter));
    }

    [HttpGet("students-per-group")]
    public async Task<IActionResult> GetStudentsPerGroup()
    {
        logger.LogInformation("GET api/Groups/students-per-group {date}", DateTime.UtcNow);
        return Respond(await service.GetStudentsPerGroupAsync());
    }

    [HttpGet("empty")]
    public async Task<IActionResult> GetEmptyGroups()
    {
        logger.LogInformation("GET api/Groups/empty {date}", DateTime.UtcNow);
        return Respond(await service.GetEmptyGroupsAsync());
    }

    [HttpGet("total-count")]
    public async Task<IActionResult> GetTotalGroupsCount()
    {
        logger.LogInformation("GET api/Groups/total-count {date}", DateTime.UtcNow);
        return Respond(await service.GetTotalGroupsCountAsync());
    }

    [HttpGet("start-dates")]
    public async Task<IActionResult> GetAllStartDates()
    {
        logger.LogInformation("GET api/Groups/start-dates {date}", DateTime.UtcNow);
        return Respond(await service.GetAllStartDatesAsync());
    }
}
