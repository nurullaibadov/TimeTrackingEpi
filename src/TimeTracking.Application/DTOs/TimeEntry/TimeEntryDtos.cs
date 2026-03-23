using TimeTracking.Domain.Enums;

namespace TimeTracking.Application.DTOs.TimeEntry;

public class TimeEntryDto { public Guid Id { get; set; } public Guid UserId { get; set; } public string UserName { get; set; } = ""; public Guid ProjectId { get; set; } public string ProjectName { get; set; } = ""; public Guid? TaskId { get; set; } public string? TaskTitle { get; set; } public string? Description { get; set; } public DateTime StartTime { get; set; } public DateTime? EndTime { get; set; } public decimal Duration { get; set; } public bool IsBillable { get; set; } public TimeEntryStatus Status { get; set; } public string? RejectionReason { get; set; } public DateTime CreatedAt { get; set; } }
public class CreateTimeEntryDto { public Guid ProjectId { get; set; } public Guid? TaskId { get; set; } public string? Description { get; set; } public DateTime StartTime { get; set; } public DateTime EndTime { get; set; } public bool IsBillable { get; set; } = true; }
public class StartTimerDto { public Guid ProjectId { get; set; } public Guid? TaskId { get; set; } public string? Description { get; set; } public bool IsBillable { get; set; } = true; }
public class UpdateTimeEntryDto { public Guid? ProjectId { get; set; } public Guid? TaskId { get; set; } public string? Description { get; set; } public DateTime? StartTime { get; set; } public DateTime? EndTime { get; set; } public bool IsBillable { get; set; } = true; }
public class TimeEntryFilterDto : PaginationDto { public Guid? UserId { get; set; } public Guid? ProjectId { get; set; } public Guid? TaskId { get; set; } public TimeEntryStatus? Status { get; set; } public DateTime? From { get; set; } public DateTime? To { get; set; } public bool? IsBillable { get; set; } }
