using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Domain.Enums;
using TimeTracking.Infrastructure.Data;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.Infrastructure.Services;
public class ReportService : IReportService
{
    private readonly IUnitOfWork _uow;
    private readonly UserManager<ApplicationUser> _um;
    private readonly AppDbContext _db;
    public ReportService(IUnitOfWork uow, UserManager<ApplicationUser> um, AppDbContext db) { _uow=uow;_um=um;_db=db; }
    public async Task<UserReportDto> GetUserReportAsync(Guid userId, DateTime from, DateTime to)
    {
        var user=await _um.FindByIdAsync(userId.ToString());
        var entries=(await _uow.TimeEntries.GetByUserIdAsync(userId,from,to)).ToList();
        return new UserReportDto{UserId=userId,UserName=user?.FullName??"",From=from,To=to,TotalHours=entries.Sum(e=>e.Duration),BillableHours=entries.Where(e=>e.IsBillable).Sum(e=>e.Duration),NonBillableHours=entries.Where(e=>!e.IsBillable).Sum(e=>e.Duration),
            DailyBreakdown=entries.GroupBy(e=>e.StartTime.Date).Select(g=>new DailyHoursDto{Date=g.Key,Hours=g.Sum(e=>e.Duration)}).OrderBy(d=>d.Date).ToList(),
            ProjectBreakdown=entries.GroupBy(e=>e.ProjectId).Select(g=>new ProjectHoursDto{ProjectId=g.Key,ProjectName=g.First().Project?.Name??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(p=>p.Hours).ToList()};
    }
    public async Task<ProjectReportDto> GetProjectReportAsync(Guid projectId, DateTime from, DateTime to)
    {
        var p=await _uow.Projects.GetProjectWithDetailsAsync(projectId);
        var entries=(await _uow.TimeEntries.GetByProjectIdAsync(projectId,from,to)).ToList();
        return new ProjectReportDto{ProjectId=projectId,ProjectName=p?.Name??"",From=from,To=to,TotalHours=entries.Sum(e=>e.Duration),BillableHours=entries.Where(e=>e.IsBillable).Sum(e=>e.Duration),
            UserBreakdown=entries.GroupBy(e=>e.UserId).Select(g=>new UserHoursDto{UserId=g.Key,UserName="",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(u=>u.Hours).ToList(),
            TaskBreakdown=entries.Where(e=>e.TaskId.HasValue).GroupBy(e=>e.TaskId!.Value).Select(g=>new TaskHoursDto{TaskId=g.Key,TaskTitle=g.First().Task?.Title??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(t=>t.Hours).ToList()};
    }
    public async Task<TeamReportDto> GetTeamReportAsync(DateTime from, DateTime to)
    {
        var all=await _db.TimeEntries.Include(te=>te.Project).Where(te=>te.StartTime>=from&&te.StartTime<=to&&!te.IsDeleted).ToListAsync();
        var users=_um.Users.ToList();
        return new TeamReportDto{From=from,To=to,TotalHours=all.Sum(e=>e.Duration),ActiveUsers=all.Select(e=>e.UserId).Distinct().Count(),ActiveProjects=all.Select(e=>e.ProjectId).Distinct().Count(),
            UserBreakdown=all.GroupBy(e=>e.UserId).Select(g=>new UserHoursDto{UserId=g.Key,UserName=users.FirstOrDefault(u=>u.Id==g.Key)?.FullName??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(u=>u.Hours).Take(10).ToList(),
            ProjectBreakdown=all.GroupBy(e=>e.ProjectId).Select(g=>new ProjectHoursDto{ProjectId=g.Key,ProjectName=g.First().Project?.Name??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(p=>p.Hours).Take(10).ToList()};
    }
    public async Task<DashboardDto> GetDashboardAsync(Guid userId)
    {
        var now=DateTime.UtcNow; var ws=now.AddDays(-(int)now.DayOfWeek); var ms=new DateTime(now.Year,now.Month,1);
        var week=(await _uow.TimeEntries.GetByUserIdAsync(userId,ws,now)).ToList();
        var month=(await _uow.TimeEntries.GetByUserIdAsync(userId,ms,now)).ToList();
        var timer=await _uow.TimeEntries.GetActiveTimerAsync(userId);
        var projects=await _uow.Projects.GetProjectsByUserIdAsync(userId);
        var tasks=await _uow.Tasks.GetTasksByUserIdAsync(userId);
        ActiveTimerDto? td=timer==null?null:new ActiveTimerDto{Id=timer.Id,ProjectName=timer.Project?.Name??"",TaskTitle=timer.Task?.Title,Description=timer.Description,StartTime=timer.StartTime,Duration=timer.Duration};
        return new DashboardDto{HoursThisWeek=week.Sum(e=>e.Duration),HoursThisMonth=month.Sum(e=>e.Duration),ActiveProjects=projects.Count(p=>p.Status==ProjectStatus.Active),OpenTasks=tasks.Count(t=>t.Status!=Domain.Enums.TaskStatus.Done&&t.Status!=Domain.Enums.TaskStatus.Cancelled),ActiveTimer=td,
            TopProjects=month.GroupBy(e=>e.ProjectId).Select(g=>new ProjectHoursDto{ProjectId=g.Key,ProjectName=g.First().Project?.Name??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(p=>p.Hours).Take(5).ToList()};
    }
    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        var now=DateTime.UtcNow; var ms=new DateTime(now.Year,now.Month,1);
        var users=_um.Users.ToList();
        var projects=(await _uow.Projects.GetAllAsync()).ToList();
        var pending=await _uow.TimeEntries.GetPendingApprovalAsync();
        var month=await _db.TimeEntries.Include(te=>te.Project).Where(te=>te.StartTime>=ms&&!te.IsDeleted).ToListAsync();
        return new AdminDashboardDto{TotalUsers=users.Count,ActiveUsers=users.Count(u=>u.IsActive),TotalProjects=projects.Count,ActiveProjects=projects.Count(p=>p.Status==ProjectStatus.Active),TotalHoursThisMonth=month.Sum(e=>e.Duration),PendingApprovals=pending.Count(),
            TopTrackers=month.GroupBy(e=>e.UserId).Select(g=>new UserHoursDto{UserId=g.Key,UserName=users.FirstOrDefault(u=>u.Id==g.Key)?.FullName??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(u=>u.Hours).Take(5).ToList(),
            TopProjects=month.GroupBy(e=>e.ProjectId).Select(g=>new ProjectHoursDto{ProjectId=g.Key,ProjectName=g.First().Project?.Name??"",Hours=g.Sum(e=>e.Duration)}).OrderByDescending(p=>p.Hours).Take(5).ToList()};
    }
}
