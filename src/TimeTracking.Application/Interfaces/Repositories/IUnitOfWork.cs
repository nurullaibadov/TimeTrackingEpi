namespace TimeTracking.Application.Interfaces.Repositories;
public interface IUnitOfWork : IDisposable
{
    IProjectRepository Projects{get;}
    ITaskRepository Tasks{get;}
    ITimeEntryRepository TimeEntries{get;}
    IClientRepository Clients{get;}
    ILeaveRequestRepository LeaveRequests{get;}
    Task<int> SaveChangesAsync(CancellationToken ct=default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
