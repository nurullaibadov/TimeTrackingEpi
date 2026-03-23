using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.Infrastructure.Services;
public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _um;
    public UserService(UserManager<ApplicationUser> um) { _um=um; }
    public async Task<UserDto> GetByIdAsync(Guid id) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); return Map(u); }
    public async Task<PagedResultDto<UserDto>> GetAllAsync(UserFilterDto f)
    {
        var q=_um.Users.AsQueryable();
        if(!string.IsNullOrEmpty(f.Search)) q=q.Where(u=>u.FirstName.Contains(f.Search)||u.LastName.Contains(f.Search)||u.Email!.Contains(f.Search));
        if(f.Role.HasValue) q=q.Where(u=>u.Role==f.Role.Value);
        if(!string.IsNullOrEmpty(f.Department)) q=q.Where(u=>u.Department==f.Department);
        if(f.IsActive.HasValue) q=q.Where(u=>u.IsActive==f.IsActive.Value);
        var total=await q.CountAsync();
        var items=await q.OrderBy(u=>u.FirstName).Skip((f.Page-1)*f.PageSize).Take(f.PageSize).ToListAsync();
        return new PagedResultDto<UserDto>{Data=items.Select(Map),TotalCount=total,Page=f.Page,PageSize=f.PageSize};
    }
    public async Task<UserDto> UpdateProfileAsync(Guid id, UpdateProfileDto dto) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); u.FirstName=dto.FirstName;u.LastName=dto.LastName;u.PhoneNumber=dto.PhoneNumber;u.Department=dto.Department;u.Position=dto.Position; await _um.UpdateAsync(u); return Map(u); }
    public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto dto) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); u.FirstName=dto.FirstName;u.LastName=dto.LastName;u.Email=dto.Email;u.UserName=dto.Email;u.PhoneNumber=dto.PhoneNumber;u.Role=dto.Role;u.Department=dto.Department;u.Position=dto.Position;u.HourlyRate=dto.HourlyRate;u.IsActive=dto.IsActive; var old=await _um.GetRolesAsync(u); await _um.RemoveFromRolesAsync(u,old); await _um.AddToRoleAsync(u,dto.Role.ToString()); await _um.UpdateAsync(u); return Map(u); }
    public async Task DeleteUserAsync(Guid id) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); await _um.DeleteAsync(u); }
    public async Task ActivateUserAsync(Guid id) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); u.IsActive=true; await _um.UpdateAsync(u); }
    public async Task DeactivateUserAsync(Guid id) { var u=await _um.FindByIdAsync(id.ToString())??throw new NotFoundException("User",id); u.IsActive=false; await _um.UpdateAsync(u); }
    private static UserDto Map(ApplicationUser u) => new(){Id=u.Id,FirstName=u.FirstName,LastName=u.LastName,FullName=u.FullName,Email=u.Email!,PhoneNumber=u.PhoneNumber,Role=u.Role,Department=u.Department,Position=u.Position,HourlyRate=u.HourlyRate,ProfilePictureUrl=u.ProfilePictureUrl,IsActive=u.IsActive,CreatedAt=u.CreatedAt};
}
