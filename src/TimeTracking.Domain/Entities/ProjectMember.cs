using TimeTracking.Domain.Common;
namespace TimeTracking.Domain.Entities;
public class ProjectMember : BaseEntity
{
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public bool IsProjectManager { get; set; }
    public decimal? HourlyRate { get; set; }
    public Project Project { get; set; } = null!;
}
