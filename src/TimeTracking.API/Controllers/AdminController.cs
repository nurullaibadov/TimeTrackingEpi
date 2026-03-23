using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.DTOs.User;
using TimeTracking.Application.DTOs.Report;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Infrastructure.Identity;

namespace TimeTracking.API.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminController : BaseController
{
    private readonly IUserService _userService;
    private readonly IReportService _reportService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(IUserService userService, IReportService reportService, UserManager<ApplicationUser> userManager)
    { _userService = userService; _reportService = reportService; _userManager = userManager; }

    /// <summary>Admin dashboard stats</summary>
    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<AdminDashboardDto>>> Dashboard()
    {
        var result = await _reportService.GetAdminDashboardAsync();
        return Ok(ApiResponse<AdminDashboardDto>.Ok(result));
    }

    /// <summary>List all users with full details</summary>
    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<PagedResultDto<UserDto>>>> GetUsers([FromQuery] UserFilterDto filter)
    {
        var result = await _userService.GetAllAsync(filter);
        return Ok(ApiResponse<PagedResultDto<UserDto>>.Ok(result));
    }

    /// <summary>Get user details</summary>
    [HttpGet("users/{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(Guid id)
    {
        var result = await _userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserDto>.Ok(result));
    }

    /// <summary>Update user role and details</summary>
    [HttpPut("users/{id:guid}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(Guid id, [FromBody] UpdateUserDto dto)
    {
        var result = await _userService.UpdateUserAsync(id, dto);
        return Ok(ApiResponse<UserDto>.Ok(result, "User updated."));
    }

    /// <summary>Activate user</summary>
    [HttpPost("users/{id:guid}/activate")]
    public async Task<ActionResult<ApiResponse>> Activate(Guid id)
    {
        await _userService.ActivateUserAsync(id);
        return Ok(ApiResponse.Ok("User activated."));
    }

    /// <summary>Deactivate user</summary>
    [HttpPost("users/{id:guid}/deactivate")]
    public async Task<ActionResult<ApiResponse>> Deactivate(Guid id)
    {
        await _userService.DeactivateUserAsync(id);
        return Ok(ApiResponse.Ok("User deactivated."));
    }

    /// <summary>Delete user (SuperAdmin only)</summary>
    [HttpDelete("users/{id:guid}"), Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult<ApiResponse>> DeleteUser(Guid id)
    {
        await _userService.DeleteUserAsync(id);
        return Ok(ApiResponse.Ok("User deleted."));
    }

    /// <summary>Get all roles</summary>
    [HttpGet("roles")]
    public ActionResult<ApiResponse<IEnumerable<string>>> GetRoles()
    {
        var roles = new[] { "SuperAdmin", "Admin", "Manager", "Employee" };
        return Ok(ApiResponse<IEnumerable<string>>.Ok(roles));
    }

    /// <summary>System stats</summary>
    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<object>>> GetStats()
    {
        var totalUsers = await _userManager.Users.CountAsync();
        var activeUsers = await _userManager.Users.CountAsync(u => u.IsActive);
        return Ok(ApiResponse<object>.Ok(new { totalUsers, activeUsers }));
    }
}
