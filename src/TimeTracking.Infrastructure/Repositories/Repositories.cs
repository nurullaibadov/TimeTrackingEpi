using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Domain.Entities;
using TimeTracking.Domain.Enums;
using TimeTracking.Infrastructure.Data;
namespace TimeTracking.Infrastructure.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext ctx) : base(ctx) { }
    public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(Guid userId, CancellationToken ct=default)
        => await _dbSet.Include(p=>p.Client).Include(p=>p.Members).Where(p=>p.Members.Any(m=>m.UserId==userId)).ToListAsync(ct);
    public async Task<Project?> GetProjectWithDetailsAsync(Guid id, CancellationToken ct=default)
        => await _dbSet.Include(p=>p.Client).Include(p=>p.Members).Include(p=>p.Tasks).Include(p=>p.TimeEntries).FirstOrDefaultAsync(p=>p.Id==id, ct);
    public async Task<bool> IsUserMemberOfProjectAsync(Guid projectId, Guid userId, CancellationToken ct=default)
        => await _context.ProjectMembers.AnyAsync(pm=>pm.ProjectId==projectId&&pm.UserId==userId, ct);
    public async Task<decimal> GetTotalHoursAsync(Guid projectId, CancellationToken ct=default)
        => await _context.TimeEntries.Where(te=>te.ProjectId==projectId&&!te.IsDeleted).SumAsync(te=>te.ManualHours??(decimal)(te.EndTime.HasValue?(te.EndTime.Value-te.StartTime).TotalHours:0), ct);
}

public class TaskRepository : GenericRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(AppDbContext ctx) : base(ctx) { }
    public async Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(Guid projectId, CancellationToken ct=default)
        => await _dbSet.Include(t=>t.Tags).ThenInclude(tt=>tt.Tag).Where(t=>t.ProjectId==projectId).ToListAsync(ct);
    public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(Guid userId, CancellationToken ct=default)
        => await _dbSet.Include(t=>t.Project).Include(t=>t.Tags).ThenInclude(tt=>tt.Tag).Where(t=>t.AssignedToId==userId).ToListAsync(ct);
    public async Task<TaskItem?> GetTaskWithDetailsAsync(Guid id, CancellationToken ct=default)
        => await _dbSet.Include(t=>t.Project).Include(t=>t.SubTasks).Include(t=>t.Tags).ThenInclude(tt=>tt.Tag).Include(t=>t.TimeEntries).FirstOrDefaultAsync(t=>t.Id==id, ct);
}

public class TimeEntryRepository : GenericRepository<TimeEntry>, ITimeEntryRepository
{
    public TimeEntryRepository(AppDbContext ctx) : base(ctx) { }
    public async Task<IEnumerable<TimeEntry>> GetByUserIdAsync(Guid userId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default)
    {
        var q=_dbSet.Include(te=>te.Project).Include(te=>te.Task).Where(te=>te.UserId==userId);
        if(from.HasValue) q=q.Where(te=>te.StartTime>=from.Value);
        if(to.HasValue) q=q.Where(te=>te.StartTime<=to.Value);
        return await q.OrderByDescending(te=>te.StartTime).ToListAsync(ct);
    }
    public async Task<IEnumerable<TimeEntry>> GetByProjectIdAsync(Guid projectId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default)
    {
        var q=_dbSet.Include(te=>te.Task).Where(te=>te.ProjectId==projectId);
        if(from.HasValue) q=q.Where(te=>te.StartTime>=from.Value);
        if(to.HasValue) q=q.Where(te=>te.StartTime<=to.Value);
        return await q.OrderByDescending(te=>te.StartTime).ToListAsync(ct);
    }
    public async Task<TimeEntry?> GetActiveTimerAsync(Guid userId, CancellationToken ct=default)
        => await _dbSet.Include(te=>te.Project).Include(te=>te.Task).FirstOrDefaultAsync(te=>te.UserId==userId&&te.Status==TimeEntryStatus.Active, ct);
    public async Task<decimal> GetTotalHoursByUserAsync(Guid userId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default)
    {
        var q=_dbSet.Where(te=>te.UserId==userId&&te.EndTime.HasValue);
        if(from.HasValue) q=q.Where(te=>te.StartTime>=from.Value);
        if(to.HasValue) q=q.Where(te=>te.StartTime<=to.Value);
        return await q.SumAsync(te=>te.ManualHours??(decimal)(te.EndTime!.Value-te.StartTime).TotalHours, ct);
    }
    public async Task<IEnumerable<TimeEntry>> GetPendingApprovalAsync(CancellationToken ct=default)
        => await _dbSet.Include(te=>te.Project).Where(te=>te.Status==TimeEntryStatus.Submitted).OrderBy(te=>te.StartTime).ToListAsync(ct);
}

public class ClientRepository : GenericRepository<Client>, IClientRepository
{
    public ClientRepository(AppDbContext ctx) : base(ctx) { }
    public async Task<Client?> GetClientWithProjectsAsync(Guid id, CancellationToken ct=default)
        => await _dbSet.Include(c=>c.Projects).FirstOrDefaultAsync(c=>c.Id==id, ct);
}

public class LeaveRequestRepository : GenericRepository<LeaveRequest>, ILeaveRequestRepository
{
    public LeaveRequestRepository(AppDbContext ctx) : base(ctx) { }
    public async Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(Guid userId, CancellationToken ct=default)
        => await _dbSet.Where(lr=>lr.UserId==userId).OrderByDescending(lr=>lr.CreatedAt).ToListAsync(ct);
    public async Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync(CancellationToken ct=default)
        => await _dbSet.Where(lr=>lr.Status==LeaveStatus.Pending).ToListAsync(ct);
}
