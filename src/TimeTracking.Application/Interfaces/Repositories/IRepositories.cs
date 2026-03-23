using TimeTracking.Domain.Entities;
namespace TimeTracking.Application.Interfaces.Repositories;
public interface IProjectRepository : IGenericRepository<Project>
{
    Task<IEnumerable<Project>> GetProjectsByUserIdAsync(Guid userId, CancellationToken ct=default);
    Task<Project?> GetProjectWithDetailsAsync(Guid id, CancellationToken ct=default);
    Task<bool> IsUserMemberOfProjectAsync(Guid projectId, Guid userId, CancellationToken ct=default);
    Task<decimal> GetTotalHoursAsync(Guid projectId, CancellationToken ct=default);
}
public interface ITaskRepository : IGenericRepository<TaskItem>
{
    Task<IEnumerable<TaskItem>> GetTasksByProjectIdAsync(Guid projectId, CancellationToken ct=default);
    Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(Guid userId, CancellationToken ct=default);
    Task<TaskItem?> GetTaskWithDetailsAsync(Guid id, CancellationToken ct=default);
}
public interface ITimeEntryRepository : IGenericRepository<TimeEntry>
{
    Task<IEnumerable<TimeEntry>> GetByUserIdAsync(Guid userId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default);
    Task<IEnumerable<TimeEntry>> GetByProjectIdAsync(Guid projectId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default);
    Task<TimeEntry?> GetActiveTimerAsync(Guid userId, CancellationToken ct=default);
    Task<decimal> GetTotalHoursByUserAsync(Guid userId, DateTime? from=null, DateTime? to=null, CancellationToken ct=default);
    Task<IEnumerable<TimeEntry>> GetPendingApprovalAsync(CancellationToken ct=default);
}
public interface IClientRepository : IGenericRepository<Client>
{
    Task<Client?> GetClientWithProjectsAsync(Guid id, CancellationToken ct=default);
}
public interface ILeaveRequestRepository : IGenericRepository<LeaveRequest>
{
    Task<IEnumerable<LeaveRequest>> GetByUserIdAsync(Guid userId, CancellationToken ct=default);
    Task<IEnumerable<LeaveRequest>> GetPendingRequestsAsync(CancellationToken ct=default);
}
