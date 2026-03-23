using TimeTracking.Domain.Common;
using TimeTracking.Domain.Enums;
namespace TimeTracking.Domain.Entities;
public class TimeEntry : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public string? Description { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? ManualHours { get; set; }
    public bool IsBillable { get; set; } = true;
    public TimeEntryStatus Status { get; set; } = TimeEntryStatus.Stopped;
    public string? RejectionReason { get; set; }
    public Guid? ApprovedById { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public decimal Duration => EndTime.HasValue ? (decimal)(EndTime.Value - StartTime).TotalHours : ManualHours ?? 0;
    public Project Project { get; set; } = null!;
    public TaskItem? Task { get; set; }
}
