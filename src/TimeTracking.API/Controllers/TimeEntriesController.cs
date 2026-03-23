using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.API.Controllers;
[Authorize]
public class TimeEntriesController : BaseController
{
    private readonly ITimeEntryService _svc;
    public TimeEntriesController(ITimeEntryService svc) { _svc=svc; }
    [HttpGet] public async Task<ActionResult<ApiResponse<PagedResultDto<TimeEntryDto>>>> GetAll([FromQuery] TimeEntryFilterDto f) { if(!IsAdmin)f.UserId=CurrentUserId; return Ok(ApiResponse<PagedResultDto<TimeEntryDto>>.Ok(await _svc.GetAllAsync(f))); }
    [HttpGet("my")] public async Task<ActionResult<ApiResponse<IEnumerable<TimeEntryDto>>>> My([FromQuery] DateTime? from,[FromQuery] DateTime? to) => Ok(ApiResponse<IEnumerable<TimeEntryDto>>.Ok(await _svc.GetUserEntriesAsync(CurrentUserId,from,to)));
    [HttpGet("active-timer")] public async Task<ActionResult<ApiResponse<TimeEntryDto?>>> ActiveTimer() => Ok(ApiResponse<TimeEntryDto?>.Ok(await _svc.GetActiveTimerAsync(CurrentUserId)));
    [HttpGet("{id:guid}")] public async Task<ActionResult<ApiResponse<TimeEntryDto>>> GetById(Guid id) => Ok(ApiResponse<TimeEntryDto>.Ok(await _svc.GetByIdAsync(id)));
    [HttpPost] public async Task<ActionResult<ApiResponse<TimeEntryDto>>> Create([FromBody] CreateTimeEntryDto dto) { var r=await _svc.CreateManualAsync(dto); return CreatedAtAction(nameof(GetById),new{id=r.Id},ApiResponse<TimeEntryDto>.Ok(r,"Created.")); }
    [HttpPost("start")] public async Task<ActionResult<ApiResponse<TimeEntryDto>>> Start([FromBody] StartTimerDto dto) => Ok(ApiResponse<TimeEntryDto>.Ok(await _svc.StartTimerAsync(dto,CurrentUserId),"Timer started."));
    [HttpPost("{id:guid}/stop")] public async Task<ActionResult<ApiResponse<TimeEntryDto>>> Stop(Guid id) => Ok(ApiResponse<TimeEntryDto>.Ok(await _svc.StopTimerAsync(id,CurrentUserId),"Timer stopped."));
    [HttpPut("{id:guid}")] public async Task<ActionResult<ApiResponse<TimeEntryDto>>> Update(Guid id,[FromBody] UpdateTimeEntryDto dto) => Ok(ApiResponse<TimeEntryDto>.Ok(await _svc.UpdateAsync(id,dto),"Updated."));
    [HttpDelete("{id:guid}")] public async Task<ActionResult<ApiResponse>> Delete(Guid id) { await _svc.DeleteAsync(id); return Ok(ApiResponse.Ok("Deleted.")); }
    [HttpPost("{id:guid}/submit")] public async Task<ActionResult<ApiResponse>> Submit(Guid id) { await _svc.SubmitForApprovalAsync(id,CurrentUserId); return Ok(ApiResponse.Ok("Submitted.")); }
    [HttpPost("{id:guid}/approve"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse>> Approve(Guid id) { await _svc.ApproveAsync(id,CurrentUserId); return Ok(ApiResponse.Ok("Approved.")); }
    [HttpPost("{id:guid}/reject"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse>> Reject(Guid id,[FromBody] RejectReq r) { await _svc.RejectAsync(id,CurrentUserId,r.Reason); return Ok(ApiResponse.Ok("Rejected.")); }
    [HttpGet("pending-approvals"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse<PagedResultDto<TimeEntryDto>>>> Pending([FromQuery] TimeEntryFilterDto f) { f.Status=Domain.Enums.TimeEntryStatus.Submitted; return Ok(ApiResponse<PagedResultDto<TimeEntryDto>>.Ok(await _svc.GetAllAsync(f))); }
}
public record RejectReq(string Reason);
