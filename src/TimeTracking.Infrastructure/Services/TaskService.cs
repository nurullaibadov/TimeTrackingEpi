using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Domain.Entities;
using TaskStatus = TimeTracking.Domain.Enums.TaskStatus;
namespace TimeTracking.Infrastructure.Services;
public class TaskService : ITaskService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    public TaskService(IUnitOfWork uow, IMapper mapper) { _uow=uow;_mapper=mapper; }
    public async Task<TaskDto> GetByIdAsync(Guid id) { var t=await _uow.Tasks.GetTaskWithDetailsAsync(id)??throw new NotFoundException("Task",id); return MapDto(t); }
    public async Task<PagedResultDto<TaskDto>> GetAllAsync(TaskFilterDto f)
    {
        var q=_uow.Tasks.Query().Include(t=>t.Project).Include(t=>t.SubTasks).Include(t=>t.Tags).ThenInclude(tt=>tt.Tag).Include(t=>t.TimeEntries);
        if(!string.IsNullOrEmpty(f.Search)) q=q.Where(t=>t.Title.Contains(f.Search));
        if(f.ProjectId.HasValue) q=q.Where(t=>t.ProjectId==f.ProjectId.Value);
        if(f.AssignedToId.HasValue) q=q.Where(t=>t.AssignedToId==f.AssignedToId.Value);
        if(f.Status.HasValue) q=q.Where(t=>t.Status==f.Status.Value);
        if(f.Priority.HasValue) q=q.Where(t=>t.Priority==f.Priority.Value);
        if(f.DueDateFrom.HasValue) q=q.Where(t=>t.DueDate>=f.DueDateFrom.Value);
        if(f.DueDateTo.HasValue) q=q.Where(t=>t.DueDate<=f.DueDateTo.Value);
        var total=await q.CountAsync();
        var items=await q.OrderByDescending(t=>t.CreatedAt).Skip((f.Page-1)*f.PageSize).Take(f.PageSize).ToListAsync();
        return new PagedResultDto<TaskDto>{Data=items.Select(MapDto),TotalCount=total,Page=f.Page,PageSize=f.PageSize};
    }
    public async Task<IEnumerable<TaskDto>> GetProjectTasksAsync(Guid pid) { var ts=await _uow.Tasks.GetTasksByProjectIdAsync(pid); return ts.Select(MapDto); }
    public async Task<IEnumerable<TaskDto>> GetUserTasksAsync(Guid uid) { var ts=await _uow.Tasks.GetTasksByUserIdAsync(uid); return ts.Select(MapDto); }
    public async Task<TaskDto> CreateAsync(CreateTaskDto dto) { var t=_mapper.Map<TaskItem>(dto); await _uow.Tasks.AddAsync(t); await _uow.SaveChangesAsync(); return await GetByIdAsync(t.Id); }
    public async Task<TaskDto> UpdateAsync(Guid id, UpdateTaskDto dto) { var t=await _uow.Tasks.GetByIdAsync(id)??throw new NotFoundException("Task",id); t.Title=dto.Title;t.Description=dto.Description;t.Status=dto.Status;t.Priority=dto.Priority;t.DueDate=dto.DueDate;t.EstimatedHours=dto.EstimatedHours;t.AssignedToId=dto.AssignedToId; await _uow.Tasks.UpdateAsync(t); await _uow.SaveChangesAsync(); return await GetByIdAsync(id); }
    public async Task DeleteAsync(Guid id) { await _uow.Tasks.SoftDeleteAsync(id); await _uow.SaveChangesAsync(); }
    public async Task<TaskDto> ChangeStatusAsync(Guid id, TaskStatus status) { var t=await _uow.Tasks.GetByIdAsync(id)??throw new NotFoundException("Task",id); t.Status=status; await _uow.Tasks.UpdateAsync(t); await _uow.SaveChangesAsync(); return await GetByIdAsync(id); }
    public async Task AssignTaskAsync(Guid id, Guid userId) { var t=await _uow.Tasks.GetByIdAsync(id)??throw new NotFoundException("Task",id); t.AssignedToId=userId; await _uow.Tasks.UpdateAsync(t); await _uow.SaveChangesAsync(); }
    private static TaskDto MapDto(TaskItem t) => new(){Id=t.Id,Title=t.Title,Description=t.Description,Status=t.Status,Priority=t.Priority,DueDate=t.DueDate,EstimatedHours=t.EstimatedHours,LoggedHours=t.TimeEntries.Sum(te=>te.Duration),ProjectId=t.ProjectId,ProjectName=t.Project?.Name??"",AssignedToId=t.AssignedToId,SubTaskCount=t.SubTasks.Count,Tags=t.Tags.Select(tt=>tt.Tag?.Name??"").ToList(),CreatedAt=t.CreatedAt};
}
