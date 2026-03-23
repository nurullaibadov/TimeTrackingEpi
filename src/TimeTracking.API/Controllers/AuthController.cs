using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.API.Controllers;
[AllowAnonymous]
public class AuthController : BaseController
{
    private readonly IAuthService _svc;
    public AuthController(IAuthService svc) { _svc=svc; }
    [HttpPost("login")] public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginDto dto) { var r=await _svc.LoginAsync(dto); return Ok(ApiResponse<AuthResponseDto>.Ok(r,"Login successful.")); }
    [HttpPost("register")] public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterDto dto) { var r=await _svc.RegisterAsync(dto); return Ok(ApiResponse<AuthResponseDto>.Ok(r,"Registration successful.")); }
    [HttpPost("refresh-token")] public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh([FromBody] RefreshTokenDto dto) { var r=await _svc.RefreshTokenAsync(dto); return Ok(ApiResponse<AuthResponseDto>.Ok(r)); }
    [HttpPost("forgot-password")] public async Task<ActionResult<ApiResponse>> Forgot([FromBody] ForgotPasswordDto dto) { await _svc.ForgotPasswordAsync(dto); return Ok(ApiResponse.Ok("Reset email sent if account exists.")); }
    [HttpPost("reset-password")] public async Task<ActionResult<ApiResponse>> Reset([FromBody] ResetPasswordDto dto) { await _svc.ResetPasswordAsync(dto); return Ok(ApiResponse.Ok("Password reset successful.")); }
    [HttpPost("change-password"),Authorize] public async Task<ActionResult<ApiResponse>> Change([FromBody] ChangePasswordDto dto) { await _svc.ChangePasswordAsync(CurrentUserId,dto); return Ok(ApiResponse.Ok("Password changed.")); }
    [HttpPost("logout"),Authorize] public async Task<ActionResult<ApiResponse>> Logout() { await _svc.LogoutAsync(CurrentUserId); return Ok(ApiResponse.Ok("Logged out.")); }
    [HttpGet("verify-email")] public async Task<ActionResult<ApiResponse>> Verify([FromQuery] string email,[FromQuery] string token) { var ok=await _svc.VerifyEmailAsync(email,token); return ok?Ok(ApiResponse.Ok("Email verified.")):BadRequest(ApiResponse.Fail("Invalid token.")); }
}
