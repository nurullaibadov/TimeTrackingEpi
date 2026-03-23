using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
using TaskStatus = TimeTracking.Domain.Enums.TaskStatus;
namespace TimeTracking.API.Controllers;
[Authorize]
public class TasksController : BaseController
{
    private readonly ITaskService _svc;
    public TasksController(ITaskService svc) { _svc=svc; }
    [HttpGet] public async Task<ActionResult<ApiResponse<PagedResultDto<TaskDto>>>> GetAll([FromQuery] TaskFilterDto f) => Ok(ApiResponse<PagedResultDto<TaskDto>>.Ok(await _svc.GetAllAsync(f)));
    [HttpGet("my")] public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> My() => Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(await _svc.GetUserTasksAsync(CurrentUserId)));
    [HttpGet("project/{pid:guid}")] public async Task<ActionResult<ApiResponse<IEnumerable<TaskDto>>>> ByProject(Guid pid) => Ok(ApiResponse<IEnumerable<TaskDto>>.Ok(await _svc.GetProjectTasksAsync(pid)));
    [HttpGet("{id:guid}")] public async Task<ActionResult<ApiResponse<TaskDto>>> GetById(Guid id) => Ok(ApiResponse<TaskDto>.Ok(await _svc.GetByIdAsync(id)));
    [HttpPost] public async Task<ActionResult<ApiResponse<TaskDto>>> Create([FromBody] CreateTaskDto dto) { var r=await _svc.CreateAsync(dto); return CreatedAtAction(nameof(GetById),new{id=r.Id},ApiResponse<TaskDto>.Ok(r,"Created.")); }
    [HttpPut("{id:guid}")] public async Task<ActionResult<ApiResponse<TaskDto>>> Update(Guid id,[FromBody] UpdateTaskDto dto) => Ok(ApiResponse<TaskDto>.Ok(await _svc.UpdateAsync(id,dto),"Updated."));
    [HttpDelete("{id:guid}")] public async Task<ActionResult<ApiResponse>> Delete(Guid id) { await _svc.DeleteAsync(id); return Ok(ApiResponse.Ok("Deleted.")); }
    [HttpPatch("{id:guid}/status")] public async Task<ActionResult<ApiResponse<TaskDto>>> Status(Guid id,[FromBody] ChangeStatusReq r) => Ok(ApiResponse<TaskDto>.Ok(await _svc.ChangeStatusAsync(id,r.Status),"Status updated."));
    [HttpPatch("{id:guid}/assign")] public async Task<ActionResult<ApiResponse>> Assign(Guid id,[FromBody] AssignReq r) { await _svc.AssignTaskAsync(id,r.UserId); return Ok(ApiResponse.Ok("Assigned.")); }
}
public record ChangeStatusReq(TaskStatus Status);
public record AssignReq(Guid UserId);
