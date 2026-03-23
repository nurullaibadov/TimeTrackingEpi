using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.Infrastructure.Services;
public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _um;
    private readonly SignInManager<ApplicationUser> _sm;
    private readonly ITokenService _ts;
    private readonly IEmailService _es;
    private readonly IConfiguration _cfg;
    public AuthService(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm, ITokenService ts, IEmailService es, IConfiguration cfg) { _um=um;_sm=sm;_ts=ts;_es=es;_cfg=cfg; }
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user=await _um.FindByEmailAsync(dto.Email)??throw new UnauthorizedException("Invalid email or password.");
        if(!user.IsActive) throw new UnauthorizedException("Account deactivated.");
        var result=await _sm.CheckPasswordSignInAsync(user,dto.Password,true);
        if(result.IsLockedOut) throw new UnauthorizedException("Account locked.");
        if(!result.Succeeded) throw new UnauthorizedException("Invalid email or password.");
        return await BuildAsync(user);
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if(await _um.FindByEmailAsync(dto.Email)!=null) throw new ConflictException("Email in use.");
        var user=new ApplicationUser{FirstName=dto.FirstName,LastName=dto.LastName,Email=dto.Email,UserName=dto.Email,Department=dto.Department,Position=dto.Position,Role=Domain.Enums.UserRole.Employee,IsActive=true};
        var r=await _um.CreateAsync(user,dto.Password);
        if(!r.Succeeded) throw new BusinessException(string.Join(", ",r.Errors.Select(e=>e.Description)));
        await _um.AddToRoleAsync(user,"Employee");
        try{await _es.SendWelcomeEmailAsync(user.Email!,user.FirstName);}catch{}
        return await BuildAsync(user);
    }
    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var principal=_ts.GetPrincipalFromExpiredToken(dto.AccessToken)??throw new UnauthorizedException("Invalid token.");
        var uid=principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value??throw new UnauthorizedException("Invalid token.");
        var user=await _um.FindByIdAsync(uid)??throw new UnauthorizedException("User not found.");
        if(user.RefreshToken!=dto.RefreshToken||user.RefreshTokenExpiry<DateTime.UtcNow) throw new UnauthorizedException("Refresh token expired.");
        return await BuildAsync(user);
    }
    public async Task ForgotPasswordAsync(ForgotPasswordDto dto) { var user=await _um.FindByEmailAsync(dto.Email); if(user==null)return; var token=await _um.GeneratePasswordResetTokenAsync(user); try{await _es.SendPasswordResetEmailAsync(user.Email!,token,user.FirstName);}catch{} }
    public async Task ResetPasswordAsync(ResetPasswordDto dto) { var user=await _um.FindByEmailAsync(dto.Email)??throw new NotFoundException("User",dto.Email); var r=await _um.ResetPasswordAsync(user,dto.Token,dto.NewPassword); if(!r.Succeeded) throw new BusinessException(string.Join(", ",r.Errors.Select(e=>e.Description))); }
    public async Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto) { var user=await _um.FindByIdAsync(userId.ToString())??throw new NotFoundException("User",userId); var r=await _um.ChangePasswordAsync(user,dto.CurrentPassword,dto.NewPassword); if(!r.Succeeded) throw new BusinessException(string.Join(", ",r.Errors.Select(e=>e.Description))); }
    public async Task LogoutAsync(Guid userId) { var user=await _um.FindByIdAsync(userId.ToString()); if(user!=null){user.RefreshToken=null;user.RefreshTokenExpiry=null;await _um.UpdateAsync(user);} }
    public async Task<bool> VerifyEmailAsync(string email, string token) { var user=await _um.FindByEmailAsync(email); if(user==null)return false; var r=await _um.ConfirmEmailAsync(user,token); return r.Succeeded; }
    public async Task ResendVerificationEmailAsync(string email) { var user=await _um.FindByEmailAsync(email); if(user==null)return; var t=await _um.GenerateEmailConfirmationTokenAsync(user); try{await _es.SendEmailVerificationAsync(user.Email!,t,user.FirstName);}catch{} }
    private async Task<AuthResponseDto> BuildAsync(ApplicationUser user)
    {
        var roles=await _um.GetRolesAsync(user);
        var mins=Convert.ToDouble(_cfg["Jwt:ExpiryMinutes"]??"60");
        var days=Convert.ToDouble(_cfg["Jwt:RefreshTokenExpiryDays"]??"7");
        var at=_ts.GenerateAccessToken(user.Id,user.Email!,user.FirstName,user.LastName,user.Role.ToString(),roles);
        var rt=_ts.GenerateRefreshToken();
        user.RefreshToken=rt; user.RefreshTokenExpiry=DateTime.UtcNow.AddDays(days);
        await _um.UpdateAsync(user);
        return new AuthResponseDto{AccessToken=at,RefreshToken=rt,ExpiresAt=DateTime.UtcNow.AddMinutes(mins),User=new UserInfoDto{Id=user.Id,FullName=user.FullName,Email=user.Email!,Role=user.Role.ToString(),ProfilePictureUrl=user.ProfilePictureUrl}};
    }
}
