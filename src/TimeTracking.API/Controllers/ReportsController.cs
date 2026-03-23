using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.API.Controllers;
[Authorize]
public class ReportsController : BaseController
{
    private readonly IReportService _svc;
    public ReportsController(IReportService svc) { _svc=svc; }
    [HttpGet("dashboard")] public async Task<ActionResult<ApiResponse<DashboardDto>>> Dashboard() => Ok(ApiResponse<DashboardDto>.Ok(await _svc.GetDashboardAsync(CurrentUserId)));
    [HttpGet("admin-dashboard"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> AdminDashboard() => Ok(ApiResponse<AdminDashboardDto>.Ok(await _svc.GetAdminDashboardAsync()));
    [HttpGet("my")] public async Task<ActionResult<ApiResponse<UserReportDto>>> MyReport([FromQuery] DateTime from,[FromQuery] DateTime to) => Ok(ApiResponse<UserReportDto>.Ok(await _svc.GetUserReportAsync(CurrentUserId,from,to)));
    [HttpGet("user/{uid:guid}"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse<UserReportDto>>> UserReport(Guid uid,[FromQuery] DateTime from,[FromQuery] DateTime to) => Ok(ApiResponse<UserReportDto>.Ok(await _svc.GetUserReportAsync(uid,from,to)));
    [HttpGet("project/{pid:guid}"),Authorize(Roles="Admin,SuperAdmin,Manager")] public async Task<ActionResult<ApiResponse<ProjectReportDto>>> ProjectReport(Guid pid,[FromQuery] DateTime from,[FromQuery] DateTime to) => Ok(ApiResponse<ProjectReportDto>.Ok(await _svc.GetProjectReportAsync(pid,from,to)));
    [HttpGet("team"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse<TeamReportDto>>> TeamReport([FromQuery] DateTime from,[FromQuery] DateTime to) => Ok(ApiResponse<TeamReportDto>.Ok(await _svc.GetTeamReportAsync(from,to)));
}
