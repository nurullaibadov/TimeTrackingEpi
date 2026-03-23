using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Domain.Entities;
using TimeTracking.Domain.Enums;
namespace TimeTracking.Infrastructure.Services;
public class TimeEntryService : ITimeEntryService
{
    private readonly IUnitOfWork _uow;
    private readonly IEmailService _es;
    public TimeEntryService(IUnitOfWork uow, IEmailService es) { _uow=uow;_es=es; }
    public async Task<TimeEntryDto> GetByIdAsync(Guid id) { var te=await _uow.TimeEntries.Query().Include(t=>t.Project).Include(t=>t.Task).FirstOrDefaultAsync(t=>t.Id==id)??throw new NotFoundException("TimeEntry",id); return Map(te); }
    public async Task<PagedResultDto<TimeEntryDto>> GetAllAsync(TimeEntryFilterDto f)
    {
        var q=_uow.TimeEntries.Query().Include(t=>t.Project).Include(t=>t.Task);
        if(f.UserId.HasValue) q=q.Where(t=>t.UserId==f.UserId.Value);
        if(f.ProjectId.HasValue) q=q.Where(t=>t.ProjectId==f.ProjectId.Value);
        if(f.Status.HasValue) q=q.Where(t=>t.Status==f.Status.Value);
        if(f.From.HasValue) q=q.Where(t=>t.StartTime>=f.From.Value);
        if(f.To.HasValue) q=q.Where(t=>t.StartTime<=f.To.Value);
        if(f.IsBillable.HasValue) q=q.Where(t=>t.IsBillable==f.IsBillable.Value);
        var total=await q.CountAsync();
        var items=await q.OrderByDescending(t=>t.StartTime).Skip((f.Page-1)*f.PageSize).Take(f.PageSize).ToListAsync();
        return new PagedResultDto<TimeEntryDto>{Data=items.Select(Map),TotalCount=total,Page=f.Page,PageSize=f.PageSize};
    }
    public async Task<IEnumerable<TimeEntryDto>> GetUserEntriesAsync(Guid userId, DateTime? from, DateTime? to) { var es=await _uow.TimeEntries.GetByUserIdAsync(userId,from,to); return es.Select(Map); }
    public async Task<TimeEntryDto> CreateManualAsync(CreateTimeEntryDto dto) { var te=new TimeEntry{ProjectId=dto.ProjectId,TaskId=dto.TaskId,Description=dto.Description,StartTime=dto.StartTime,EndTime=dto.EndTime,IsBillable=dto.IsBillable,Status=TimeEntryStatus.Stopped}; await _uow.TimeEntries.AddAsync(te); await _uow.SaveChangesAsync(); return await GetByIdAsync(te.Id); }
    public async Task<TimeEntryDto> StartTimerAsync(StartTimerDto dto, Guid userId) { var active=await _uow.TimeEntries.GetActiveTimerAsync(userId); if(active!=null){active.EndTime=DateTime.UtcNow;active.Status=TimeEntryStatus.Stopped;await _uow.TimeEntries.UpdateAsync(active);} var te=new TimeEntry{UserId=userId,ProjectId=dto.ProjectId,TaskId=dto.TaskId,Description=dto.Description,StartTime=DateTime.UtcNow,IsBillable=dto.IsBillable,Status=TimeEntryStatus.Active}; await _uow.TimeEntries.AddAsync(te); await _uow.SaveChangesAsync(); return await GetByIdAsync(te.Id); }
    public async Task<TimeEntryDto> StopTimerAsync(Guid id, Guid userId) { var te=await _uow.TimeEntries.GetByIdAsync(id)??throw new NotFoundException("TimeEntry",id); if(te.UserId!=userId)throw new ForbiddenException(); if(te.Status!=TimeEntryStatus.Active)throw new BusinessException("Not running."); te.EndTime=DateTime.UtcNow;te.Status=TimeEntryStatus.Stopped; await _uow.TimeEntries.UpdateAsync(te); await _uow.SaveChangesAsync(); return await GetByIdAsync(id); }
    public async Task<TimeEntryDto> UpdateAsync(Guid id, UpdateTimeEntryDto dto) { var te=await _uow.TimeEntries.GetByIdAsync(id)??throw new NotFoundException("TimeEntry",id); if(dto.ProjectId.HasValue)te.ProjectId=dto.ProjectId.Value; if(dto.TaskId.HasValue)te.TaskId=dto.TaskId; if(dto.Description!=null)te.Description=dto.Description; if(dto.StartTime.HasValue)te.StartTime=dto.StartTime.Value; if(dto.EndTime.HasValue)te.EndTime=dto.EndTime.Value; te.IsBillable=dto.IsBillable; await _uow.TimeEntries.UpdateAsync(te); await _uow.SaveChangesAsync(); return await GetByIdAsync(id); }
    public async Task DeleteAsync(Guid id) { await _uow.TimeEntries.SoftDeleteAsync(id); await _uow.SaveChangesAsync(); }
    public async Task SubmitForApprovalAsync(Guid id, Guid userId) { var te=await _uow.TimeEntries.GetByIdAsync(id)??throw new NotFoundException("TimeEntry",id); if(te.UserId!=userId)throw new ForbiddenException(); if(te.Status!=TimeEntryStatus.Stopped)throw new BusinessException("Must be stopped first."); te.Status=TimeEntryStatus.Submitted; await _uow.TimeEntries.UpdateAsync(te); await _uow.SaveChangesAsync(); }
    public async Task ApproveAsync(Guid id, Guid approverId) { var te=await _uow.TimeEntries.GetByIdAsync(id)??throw new NotFoundException("TimeEntry",id); if(te.Status!=TimeEntryStatus.Submitted)throw new BusinessException("Must be submitted."); te.Status=TimeEntryStatus.Approved;te.ApprovedById=approverId;te.ApprovedAt=DateTime.UtcNow; await _uow.TimeEntries.UpdateAsync(te); await _uow.SaveChangesAsync(); try{await _es.SendTimeEntryApprovedEmailAsync("",te.Description??"Time Entry");}catch{} }
    public async Task RejectAsync(Guid id, Guid approverId, string reason) { var te=await _uow.TimeEntries.GetByIdAsync(id)??throw new NotFoundException("TimeEntry",id); if(te.Status!=TimeEntryStatus.Submitted)throw new BusinessException("Must be submitted."); te.Status=TimeEntryStatus.Rejected;te.RejectionReason=reason;te.ApprovedById=approverId;te.ApprovedAt=DateTime.UtcNow; await _uow.TimeEntries.UpdateAsync(te); await _uow.SaveChangesAsync(); try{await _es.SendTimeEntryRejectedEmailAsync("",te.Description??"Time Entry",reason);}catch{} }
    public async Task<TimeEntryDto?> GetActiveTimerAsync(Guid userId) { var te=await _uow.TimeEntries.GetActiveTimerAsync(userId); return te==null?null:Map(te); }
    private static TimeEntryDto Map(TimeEntry te) => new(){Id=te.Id,UserId=te.UserId,UserName="",ProjectId=te.ProjectId,ProjectName=te.Project?.Name??"",TaskId=te.TaskId,TaskTitle=te.Task?.Title,Description=te.Description,StartTime=te.StartTime,EndTime=te.EndTime,Duration=te.Duration,IsBillable=te.IsBillable,Status=te.Status,RejectionReason=te.RejectionReason,CreatedAt=te.CreatedAt};
}
