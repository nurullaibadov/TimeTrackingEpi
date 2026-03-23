using AutoMapper;
using TimeTracking.Application.DTOs;
using TimeTracking.Domain.Entities;
namespace TimeTracking.Application.Mappings;
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Project, ProjectDto>()
            .ForMember(d => d.ClientName, o => o.MapFrom(s => s.Client != null ? s.Client.Name : null))
            .ForMember(d => d.MemberCount, o => o.MapFrom(s => s.Members.Count))
            .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count))
            .ForMember(d => d.TotalHours, o => o.Ignore());
        CreateMap<CreateProjectDto, Project>();
        CreateMap<UpdateProjectDto, Project>();
        CreateMap<TaskItem, TaskDto>()
            .ForMember(d => d.ProjectName, o => o.MapFrom(s => s.Project != null ? s.Project.Name : ""))
            .ForMember(d => d.AssignedToName, o => o.Ignore())
            .ForMember(d => d.SubTaskCount, o => o.MapFrom(s => s.SubTasks.Count))
            .ForMember(d => d.LoggedHours, o => o.MapFrom(s => s.TimeEntries.Sum(e => e.Duration)))
            .ForMember(d => d.Tags, o => o.MapFrom(s => s.Tags.Select(t => t.Tag.Name).ToList()));
        CreateMap<CreateTaskDto, TaskItem>();
        CreateMap<UpdateTaskDto, TaskItem>();
        CreateMap<TimeEntry, TimeEntryDto>()
            .ForMember(d => d.UserName, o => o.Ignore())
            .ForMember(d => d.ProjectName, o => o.MapFrom(s => s.Project != null ? s.Project.Name : ""))
            .ForMember(d => d.TaskTitle, o => o.MapFrom(s => s.Task != null ? s.Task.Title : null));
        CreateMap<CreateTimeEntryDto, TimeEntry>();
    }
}
