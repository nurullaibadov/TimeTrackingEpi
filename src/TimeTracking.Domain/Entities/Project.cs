using TimeTracking.Domain.Common;
using TimeTracking.Domain.Enums;
namespace TimeTracking.Domain.Entities;
public class Project : BaseEntity
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? Code { get; set; }
    public string? Color { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal? BudgetHours { get; set; }
    public bool IsBillable { get; set; } = true;
    public Guid? ClientId { get; set; }
    public Client? Client { get; set; }
    public ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
}
