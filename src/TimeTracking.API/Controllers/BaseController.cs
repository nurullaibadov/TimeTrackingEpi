using Microsoft.AspNetCore.Mvc;
using TimeTracking.API.Extensions;
namespace TimeTracking.API.Controllers;
[ApiController][Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    protected Guid CurrentUserId { get { var s=HttpContext.RequestServices.GetRequiredService<ICurrentUserService>(); return s.UserId??throw new Application.Exceptions.UnauthorizedException(); } }
    protected bool IsAdmin { get { var s=HttpContext.RequestServices.GetRequiredService<ICurrentUserService>(); return s.IsAdmin; } }
}
