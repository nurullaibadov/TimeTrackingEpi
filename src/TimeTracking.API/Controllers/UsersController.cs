using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.API.Controllers;
[Authorize]
public class UsersController : BaseController
{
    private readonly IUserService _svc;
    public UsersController(IUserService svc) { _svc=svc; }
    [HttpGet("me")] public async Task<ActionResult<ApiResponse<UserDto>>> Me() => Ok(ApiResponse<UserDto>.Ok(await _svc.GetByIdAsync(CurrentUserId)));
    [HttpPut("me")] public async Task<ActionResult<ApiResponse<UserDto>>> UpdateMe([FromBody] UpdateProfileDto dto) => Ok(ApiResponse<UserDto>.Ok(await _svc.UpdateProfileAsync(CurrentUserId,dto),"Profile updated."));
    [HttpGet,Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse<PagedResultDto<UserDto>>>> GetAll([FromQuery] UserFilterDto f) => Ok(ApiResponse<PagedResultDto<UserDto>>.Ok(await _svc.GetAllAsync(f)));
    [HttpGet("{id:guid}"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse<UserDto>>> GetById(Guid id) => Ok(ApiResponse<UserDto>.Ok(await _svc.GetByIdAsync(id)));
    [HttpPut("{id:guid}"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse<UserDto>>> Update(Guid id,[FromBody] UpdateUserDto dto) => Ok(ApiResponse<UserDto>.Ok(await _svc.UpdateUserAsync(id,dto),"Updated."));
    [HttpDelete("{id:guid}"),Authorize(Roles="SuperAdmin")] public async Task<ActionResult<ApiResponse>> Delete(Guid id) { await _svc.DeleteUserAsync(id); return Ok(ApiResponse.Ok("Deleted.")); }
    [HttpPost("{id:guid}/activate"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse>> Activate(Guid id) { await _svc.ActivateUserAsync(id); return Ok(ApiResponse.Ok("Activated.")); }
    [HttpPost("{id:guid}/deactivate"),Authorize(Roles="Admin,SuperAdmin")] public async Task<ActionResult<ApiResponse>> Deactivate(Guid id) { await _svc.DeactivateUserAsync(id); return Ok(ApiResponse.Ok("Deactivated.")); }
}
