using TimeTracking.Domain.Common;
using TimeTracking.Domain.Enums;
using TaskStatus = TimeTracking.Domain.Enums.TaskStatus;
namespace TimeTracking.Domain.Entities;
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? AssignedToId { get; set; }
    public Guid? ParentTaskId { get; set; }
    public Project Project { get; set; } = null!;
    public TaskItem? ParentTask { get; set; }
    public ICollection<TaskItem> SubTasks { get; set; } = new List<TaskItem>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<TaskTag> Tags { get; set; } = new List<TaskTag>();
}
