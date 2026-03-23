using TimeTracking.Domain.Common;
using TimeTracking.Domain.Enums;
namespace TimeTracking.Domain.Entities;
public class LeaveRequest : BaseEntity
{
    public Guid UserId { get; set; }
    public LeaveType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public Guid? ReviewedById { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNote { get; set; }
}
