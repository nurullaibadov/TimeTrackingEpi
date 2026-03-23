using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Domain.Common;
using TimeTracking.Infrastructure.Data;
namespace TimeTracking.Infrastructure.Repositories;
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;
    public GenericRepository(AppDbContext context) { _context=context; _dbSet=context.Set<T>(); }
    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct=default) => await _dbSet.FirstOrDefaultAsync(e=>e.Id==id, ct);
    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct=default) => await _dbSet.ToListAsync(ct);
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T,bool>> predicate, CancellationToken ct=default) => await _dbSet.Where(predicate).ToListAsync(ct);
    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T,bool>> predicate, CancellationToken ct=default) => await _dbSet.FirstOrDefaultAsync(predicate, ct);
    public async Task<bool> AnyAsync(Expression<Func<T,bool>> predicate, CancellationToken ct=default) => await _dbSet.AnyAsync(predicate, ct);
    public async Task<int> CountAsync(Expression<Func<T,bool>>? predicate=null, CancellationToken ct=default) => predicate==null ? await _dbSet.CountAsync(ct) : await _dbSet.CountAsync(predicate, ct);
    public async Task<T> AddAsync(T entity, CancellationToken ct=default) { await _dbSet.AddAsync(entity, ct); return entity; }
    public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct=default) => await _dbSet.AddRangeAsync(entities, ct);
    public Task UpdateAsync(T entity, CancellationToken ct=default) { _dbSet.Update(entity); return Task.CompletedTask; }
    public Task DeleteAsync(T entity, CancellationToken ct=default) { _dbSet.Remove(entity); return Task.CompletedTask; }
    public async Task SoftDeleteAsync(Guid id, CancellationToken ct=default) { var e=await GetByIdAsync(id,ct); if(e!=null){e.IsDeleted=true;e.DeletedAt=DateTime.UtcNow;_dbSet.Update(e);} }
    public IQueryable<T> Query() => _dbSet.AsQueryable();
}
