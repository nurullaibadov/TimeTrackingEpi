using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TimeTracking.Domain.Entities;
using TimeTracking.Infrastructure.Identity;
namespace TimeTracking.Infrastructure.Data;
public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TimeEntry> TimeEntries => Set<TimeEntry>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<TaskTag> TaskTags => Set<TaskTag>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<ApplicationUser>().ToTable("Users");
        b.Entity<IdentityRole<Guid>>().ToTable("Roles");
        b.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        b.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        b.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        b.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        b.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
        b.Entity<Project>().HasQueryFilter(e => !e.IsDeleted);
        b.Entity<TaskItem>().HasQueryFilter(e => !e.IsDeleted);
        b.Entity<TimeEntry>().HasQueryFilter(e => !e.IsDeleted);
        b.Entity<Client>().HasQueryFilter(e => !e.IsDeleted);
        b.Entity<LeaveRequest>().HasQueryFilter(e => !e.IsDeleted);
        b.Entity<TaskTag>().HasKey(tt => new { tt.TaskId, tt.TagId });
        b.Entity<ApplicationUser>().HasMany(u=>u.ProjectMembers).WithOne().HasForeignKey(pm=>pm.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ApplicationUser>().HasMany(u=>u.TimeEntries).WithOne().HasForeignKey(te=>te.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ApplicationUser>().HasMany(u=>u.AssignedTasks).WithOne().HasForeignKey(t=>t.AssignedToId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<ApplicationUser>().HasMany(u=>u.LeaveRequests).WithOne().HasForeignKey(lr=>lr.UserId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Project>().Property(p=>p.Budget).HasPrecision(18,2);
        b.Entity<Project>().Property(p=>p.BudgetHours).HasPrecision(10,2);
        b.Entity<ApplicationUser>().Property(u=>u.HourlyRate).HasPrecision(10,2);
        b.Entity<ProjectMember>().Property(pm=>pm.HourlyRate).HasPrecision(10,2);
        b.Entity<TimeEntry>().Property(te=>te.ManualHours).HasPrecision(10,2);
        b.Entity<TaskItem>().Property(t=>t.EstimatedHours).HasPrecision(10,2);
    }
    public override async Task<int> SaveChangesAsync(CancellationToken ct=default)
    {
        foreach (var entry in ChangeTracker.Entries<Domain.Common.BaseEntity>())
        {
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = DateTime.UtcNow;
            else if (entry.State == EntityState.Modified) entry.Entity.UpdatedAt = DateTime.UtcNow;
        }
        return await base.SaveChangesAsync(ct);
    }
}
