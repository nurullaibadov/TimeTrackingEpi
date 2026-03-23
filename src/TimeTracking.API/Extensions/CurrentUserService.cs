using System.Security.Claims;
namespace TimeTracking.API.Extensions;
public interface ICurrentUserService { Guid? UserId{get;} string? Email{get;} string? Role{get;} bool IsAuthenticated{get;} bool IsAdmin{get;} }
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _a;
    public CurrentUserService(IHttpContextAccessor a) { _a=a; }
    public Guid? UserId { get { var id=_a.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier); return Guid.TryParse(id,out var g)?g:null; } }
    public string? Email => _a.HttpContext?.User?.FindFirstValue(ClaimTypes.Email);
    public string? Role => _a.HttpContext?.User?.FindFirstValue("role");
    public bool IsAuthenticated => _a.HttpContext?.User?.Identity?.IsAuthenticated??false;
    public bool IsAdmin => Role is "Admin" or "SuperAdmin";
}
