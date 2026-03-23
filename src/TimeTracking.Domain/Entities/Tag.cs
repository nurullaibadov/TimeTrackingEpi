using TimeTracking.Domain.Common;
namespace TimeTracking.Domain.Entities;
public class Tag : BaseEntity
{
    public string Name { get; set; } = "";
    public string? Color { get; set; }
    public ICollection<TaskTag> TaskTags { get; set; } = new List<TaskTag>();
}
public class TaskTag
{
    public Guid TaskId { get; set; }
    public Guid TagId { get; set; }
    public TaskItem Task { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}
