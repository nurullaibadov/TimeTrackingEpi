using Microsoft.EntityFrameworkCore.Storage;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Infrastructure.Data;
namespace TimeTracking.Infrastructure.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _tx;
    public IProjectRepository Projects{get;}
    public ITaskRepository Tasks{get;}
    public ITimeEntryRepository TimeEntries{get;}
    public IClientRepository Clients{get;}
    public ILeaveRequestRepository LeaveRequests{get;}
    public UnitOfWork(AppDbContext ctx) { _context=ctx; Projects=new ProjectRepository(ctx); Tasks=new TaskRepository(ctx); TimeEntries=new TimeEntryRepository(ctx); Clients=new ClientRepository(ctx); LeaveRequests=new LeaveRequestRepository(ctx); }
    public async Task<int> SaveChangesAsync(CancellationToken ct=default) => await _context.SaveChangesAsync(ct);
    public async Task BeginTransactionAsync() => _tx=await _context.Database.BeginTransactionAsync();
    public async Task CommitTransactionAsync() { if(_tx!=null){await _tx.CommitAsync();await _tx.DisposeAsync();_tx=null;} }
    public async Task RollbackTransactionAsync() { if(_tx!=null){await _tx.RollbackAsync();await _tx.DisposeAsync();_tx=null;} }
    public void Dispose() { _tx?.Dispose(); _context.Dispose(); }
}
