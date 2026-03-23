using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.API.Controllers;
[Authorize]
public class ProjectsController : BaseController
{
    private readonly IProjectService _svc;
    public ProjectsController(IProjectService svc) { _svc=svc; }
    [HttpGet] public async Task<ActionResult<ApiResponse<PagedResultDto<ProjectDto>>>> GetAll([FromQuery] ProjectFilterDto f) { if(!IsAdmin)f.UserId=CurrentUserId; return Ok(ApiResponse<PagedResultDto<ProjectDto>>.Ok(await _svc.GetAllAsync(f))); }
    [HttpGet("my")] public async Task<ActionResult<ApiResponse<IEnumerable<ProjectDto>>>> My() => Ok(ApiResponse<IEnumerable<ProjectDto>>.Ok(await _svc.GetUserProjectsAsync(CurrentUserId)));
    [HttpGet("{id:guid}")] public async Task<ActionResult<ApiResponse<ProjectDto>>> GetById(Guid id) => Ok(ApiResponse<ProjectDto>.Ok(await _svc.GetByIdAsync(id)));
    [HttpGet("{id:guid}/stats")] public async Task<ActionResult<ApiResponse<ProjectStatsDto>>> Stats(Guid id) => Ok(ApiResponse<ProjectStatsDto>.Ok(await _svc.GetStatsAsync(id)));
    [HttpPost,Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse<ProjectDto>>> Create([FromBody] CreateProjectDto dto) { var r=await _svc.CreateAsync(dto); return CreatedAtAction(nameof(GetById),new{id=r.Id},ApiResponse<ProjectDto>.Ok(r,"Created.")); }
    [HttpPut("{id:guid}"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse<ProjectDto>>> Update(Guid id,[FromBody] UpdateProjectDto dto) => Ok(ApiResponse<ProjectDto>.Ok(await _svc.UpdateAsync(id,dto),"Updated."));
    [HttpDelete("{id:guid}"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse>> Delete(Guid id) { await _svc.DeleteAsync(id); return Ok(ApiResponse.Ok("Deleted.")); }
    [HttpPost("{id:guid}/members"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse>> AddMember(Guid id,[FromBody] AddProjectMemberDto dto) { await _svc.AddMemberAsync(id,dto); return Ok(ApiResponse.Ok("Member added.")); }
    [HttpDelete("{id:guid}/members/{uid:guid}"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse>> RemoveMember(Guid id,Guid uid) { await _svc.RemoveMemberAsync(id,uid); return Ok(ApiResponse.Ok("Member removed.")); }
}
