using Microsoft.AspNetCore.Identity;
using TimeTracking.Domain.Enums;
using TimeTracking.Domain.Entities;
namespace TimeTracking.Infrastructure.Identity;
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName{get;set;}="";
    public string LastName{get;set;}="";
    public string FullName => $"{FirstName} {LastName}";
    public UserRole Role{get;set;}=UserRole.Employee;
    public string? ProfilePictureUrl{get;set;}
    public string? Department{get;set;}
    public string? Position{get;set;}
    public decimal HourlyRate{get;set;}
    public bool IsActive{get;set;}=true;
    public new DateTime CreatedAt{get;set;}=DateTime.UtcNow;
    public DateTime? UpdatedAt{get;set;}
    public string? RefreshToken{get;set;}
    public DateTime? RefreshTokenExpiry{get;set;}
    public ICollection<ProjectMember> ProjectMembers{get;set;}=new List<ProjectMember>();
    public ICollection<TimeEntry> TimeEntries{get;set;}=new List<TimeEntry>();
    public ICollection<TaskItem> AssignedTasks{get;set;}=new List<TaskItem>();
    public ICollection<LeaveRequest> LeaveRequests{get;set;}=new List<LeaveRequest>();
}
