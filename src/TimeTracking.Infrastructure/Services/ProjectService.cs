using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Application.DTOs;
using TimeTracking.Application.Exceptions;
using TimeTracking.Application.Interfaces.Repositories;
using TimeTracking.Application.Interfaces.Services;
using TimeTracking.Domain.Entities;
using TimeTracking.Infrastructure.Data;
namespace TimeTracking.Infrastructure.Services;
public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;
    public ProjectService(IUnitOfWork uow, IMapper mapper, AppDbContext db) { _uow=uow;_mapper=mapper;_db=db; }
    public async Task<ProjectDto> GetByIdAsync(Guid id) { var p=await _uow.Projects.GetProjectWithDetailsAsync(id)??throw new NotFoundException("Project",id); var d=_mapper.Map<ProjectDto>(p); d.TotalHours=p.TimeEntries.Sum(te=>te.Duration); return d; }
    public async Task<PagedResultDto<ProjectDto>> GetAllAsync(ProjectFilterDto f)
    {
        var q=_db.Projects.Include(p=>p.Client).Include(p=>p.Members).Include(p=>p.Tasks).Include(p=>p.TimeEntries).Where(p=>!p.IsDeleted).AsQueryable();
        if(!string.IsNullOrEmpty(f.Search)) q=q.Where(p=>p.Name.Contains(f.Search)||(p.Code!=null&&p.Code.Contains(f.Search)));
        if(f.Status.HasValue) q=q.Where(p=>p.Status==f.Status.Value);
        if(f.ClientId.HasValue) q=q.Where(p=>p.ClientId==f.ClientId.Value);
        if(f.UserId.HasValue) q=q.Where(p=>p.Members.Any(m=>m.UserId==f.UserId.Value));
        var total=await q.CountAsync();
        var items=await q.OrderByDescending(p=>p.CreatedAt).Skip((f.Page-1)*f.PageSize).Take(f.PageSize).ToListAsync();
        return new PagedResultDto<ProjectDto>{Data=items.Select(p=>{var d=_mapper.Map<ProjectDto>(p);d.TotalHours=p.TimeEntries.Sum(te=>te.Duration);return d;}),TotalCount=total,Page=f.Page,PageSize=f.PageSize};
    }
    public async Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(Guid userId) { var ps=await _db.Projects.Include(p=>p.Client).Include(p=>p.Members).Where(p=>!p.IsDeleted&&p.Members.Any(m=>m.UserId==userId)).ToListAsync(); return ps.Select(p=>_mapper.Map<ProjectDto>(p)); }
    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto) { var p=_mapper.Map<Project>(dto); _db.Projects.Add(p); await _db.SaveChangesAsync(); if(dto.MemberIds?.Any()==true){foreach(var uid in dto.MemberIds)_db.ProjectMembers.Add(new ProjectMember{ProjectId=p.Id,UserId=uid});await _db.SaveChangesAsync();} return await GetByIdAsync(p.Id); }
    public async Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto dto) { var p=await _db.Projects.FirstOrDefaultAsync(x=>x.Id==id&&!x.IsDeleted)??throw new NotFoundException("Project",id); _mapper.Map(dto,p); await _db.SaveChangesAsync(); return await GetByIdAsync(id); }
    public async Task DeleteAsync(Guid id) { var p=await _db.Projects.FirstOrDefaultAsync(x=>x.Id==id)??throw new NotFoundException("Project",id); p.IsDeleted=true;p.DeletedAt=DateTime.UtcNow; await _db.SaveChangesAsync(); }
    public async Task AddMemberAsync(Guid projectId, AddProjectMemberDto dto) { var exists=await _db.ProjectMembers.AnyAsync(pm=>pm.ProjectId==projectId&&pm.UserId==dto.UserId); if(exists) throw new ConflictException("Already a member."); _db.ProjectMembers.Add(new ProjectMember{ProjectId=projectId,UserId=dto.UserId,IsProjectManager=dto.IsProjectManager,HourlyRate=dto.HourlyRate}); await _db.SaveChangesAsync(); }
    public async Task RemoveMemberAsync(Guid projectId, Guid userId) { var m=await _db.ProjectMembers.FirstOrDefaultAsync(pm=>pm.ProjectId==projectId&&pm.UserId==userId); if(m!=null){_db.ProjectMembers.Remove(m);await _db.SaveChangesAsync();} }
    public async Task<ProjectStatsDto> GetStatsAsync(Guid id) { var p=await _uow.Projects.GetProjectWithDetailsAsync(id)??throw new NotFoundException("Project",id); var th=p.TimeEntries.Sum(te=>te.Duration); var bh=p.TimeEntries.Where(te=>te.IsBillable).Sum(te=>te.Duration); return new ProjectStatsDto{ProjectId=p.Id,ProjectName=p.Name,TotalHours=th,BillableHours=bh,TotalTasks=p.Tasks.Count,CompletedTasks=p.Tasks.Count(t=>t.Status==Domain.Enums.TaskStatus.Done),MemberCount=p.Members.Count,Budget=p.Budget,BudgetHours=p.BudgetHours,BudgetUsedPercent=p.BudgetHours>0?Math.Round(th/p.BudgetHours.Value*100,2):0}; }
}
