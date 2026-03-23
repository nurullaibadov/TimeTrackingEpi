using TimeTracking.Domain.Enums;
using TaskStatus = TimeTracking.Domain.Enums.TaskStatus;

namespace TimeTracking.Application.DTOs;

// ── Pagination ──────────────────────────────────────
public class PaginationDto
{
    private int _pageSize = 10;
    public int Page { get; set; } = 1;
    public int PageSize { get => _pageSize; set => _pageSize = value > 100 ? 100 : value; }
    public string? SortBy { get; set; }
    public bool SortDesc { get; set; }
}

public class PagedResultDto<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public static ApiResponse<T> Ok(T data, string? msg = null) => new() { Success=true, Data=data, Message=msg };
    public static ApiResponse<T> Fail(string msg, IEnumerable<string>? errors=null) => new() { Success=false, Message=msg, Errors=errors };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public IEnumerable<string>? Errors { get; set; }
    public static ApiResponse Ok(string? msg=null) => new() { Success=true, Message=msg };
    public static ApiResponse Fail(string msg, IEnumerable<string>? errors=null) => new() { Success=false, Message=msg, Errors=errors };
}

// ── Auth ────────────────────────────────────────────
public class LoginDto { public string Email{get;set;}=""; public string Password{get;set;}=""; public bool RememberMe{get;set;} }
public class RegisterDto { public string FirstName{get;set;}=""; public string LastName{get;set;}=""; public string Email{get;set;}=""; public string Password{get;set;}=""; public string ConfirmPassword{get;set;}=""; public string? Department{get;set;} public string? Position{get;set;} }
public class AuthResponseDto { public string AccessToken{get;set;}=""; public string RefreshToken{get;set;}=""; public DateTime ExpiresAt{get;set;} public UserInfoDto User{get;set;}=null!; }
public class UserInfoDto { public Guid Id{get;set;} public string FullName{get;set;}=""; public string Email{get;set;}=""; public string Role{get;set;}=""; public string? ProfilePictureUrl{get;set;} }
public class RefreshTokenDto { public string AccessToken{get;set;}=""; public string RefreshToken{get;set;}=""; }
public class ForgotPasswordDto { public string Email{get;set;}=""; }
public class ResetPasswordDto { public string Email{get;set;}=""; public string Token{get;set;}=""; public string NewPassword{get;set;}=""; public string ConfirmPassword{get;set;}=""; }
public class ChangePasswordDto { public string CurrentPassword{get;set;}=""; public string NewPassword{get;set;}=""; public string ConfirmPassword{get;set;}=""; }

// ── User ────────────────────────────────────────────
public class UserDto { public Guid Id{get;set;} public string FirstName{get;set;}=""; public string LastName{get;set;}=""; public string FullName{get;set;}=""; public string Email{get;set;}=""; public string? PhoneNumber{get;set;} public UserRole Role{get;set;} public string? Department{get;set;} public string? Position{get;set;} public decimal HourlyRate{get;set;} public string? ProfilePictureUrl{get;set;} public bool IsActive{get;set;} public DateTime CreatedAt{get;set;} }
public class UpdateProfileDto { public string FirstName{get;set;}=""; public string LastName{get;set;}=""; public string? PhoneNumber{get;set;} public string? Department{get;set;} public string? Position{get;set;} }
public class UpdateUserDto { public string FirstName{get;set;}=""; public string LastName{get;set;}=""; public string Email{get;set;}=""; public string? PhoneNumber{get;set;} public UserRole Role{get;set;} public string? Department{get;set;} public string? Position{get;set;} public decimal HourlyRate{get;set;} public bool IsActive{get;set;} }
public class UserFilterDto : PaginationDto { public string? Search{get;set;} public UserRole? Role{get;set;} public string? Department{get;set;} public bool? IsActive{get;set;} }

// ── Client ──────────────────────────────────────────
public class ClientDto { public Guid Id{get;set;} public string Name{get;set;}=""; public string? Email{get;set;} public string? Phone{get;set;} public string? Address{get;set;} public string? ContactPerson{get;set;} public bool IsActive{get;set;}=true; }

// ── Project ─────────────────────────────────────────
public class ProjectDto { public Guid Id{get;set;} public string Name{get;set;}=""; public string? Description{get;set;} public string? Code{get;set;} public string? Color{get;set;} public ProjectStatus Status{get;set;} public DateTime? StartDate{get;set;} public DateTime? EndDate{get;set;} public decimal? Budget{get;set;} public decimal? BudgetHours{get;set;} public bool IsBillable{get;set;} public Guid? ClientId{get;set;} public string? ClientName{get;set;} public int MemberCount{get;set;} public int TaskCount{get;set;} public decimal TotalHours{get;set;} public DateTime CreatedAt{get;set;} }
public class CreateProjectDto { public string Name{get;set;}=""; public string? Description{get;set;} public string? Code{get;set;} public string? Color{get;set;} public DateTime? StartDate{get;set;} public DateTime? EndDate{get;set;} public decimal? Budget{get;set;} public decimal? BudgetHours{get;set;} public bool IsBillable{get;set;}=true; public Guid? ClientId{get;set;} public List<Guid>? MemberIds{get;set;} }
public class UpdateProjectDto { public string Name{get;set;}=""; public string? Description{get;set;} public string? Code{get;set;} public string? Color{get;set;} public ProjectStatus Status{get;set;} public DateTime? StartDate{get;set;} public DateTime? EndDate{get;set;} public decimal? Budget{get;set;} public decimal? BudgetHours{get;set;} public bool IsBillable{get;set;} public Guid? ClientId{get;set;} }
public class AddProjectMemberDto { public Guid UserId{get;set;} public bool IsProjectManager{get;set;} public decimal? HourlyRate{get;set;} }
public class ProjectFilterDto : PaginationDto { public string? Search{get;set;} public ProjectStatus? Status{get;set;} public Guid? ClientId{get;set;} public Guid? UserId{get;set;} }
public class ProjectStatsDto { public Guid ProjectId{get;set;} public string ProjectName{get;set;}=""; public decimal TotalHours{get;set;} public decimal BillableHours{get;set;} public int TotalTasks{get;set;} public int CompletedTasks{get;set;} public int MemberCount{get;set;} public decimal? Budget{get;set;} public decimal? BudgetHours{get;set;} public decimal BudgetUsedPercent{get;set;} }

// ── Task ────────────────────────────────────────────
public class TaskDto { public Guid Id{get;set;} public string Title{get;set;}=""; public string? Description{get;set;} public TaskStatus Status{get;set;} public TaskPriority Priority{get;set;} public DateTime? DueDate{get;set;} public decimal? EstimatedHours{get;set;} public decimal LoggedHours{get;set;} public Guid ProjectId{get;set;} public string ProjectName{get;set;}=""; public Guid? AssignedToId{get;set;} public string? AssignedToName{get;set;} public Guid? ParentTaskId{get;set;} public int SubTaskCount{get;set;} public List<string> Tags{get;set;}=new(); public DateTime CreatedAt{get;set;} }
public class CreateTaskDto { public string Title{get;set;}=""; public string? Description{get;set;} public TaskPriority Priority{get;set;}=TaskPriority.Medium; public DateTime? DueDate{get;set;} public decimal? EstimatedHours{get;set;} public Guid ProjectId{get;set;} public Guid? AssignedToId{get;set;} public Guid? ParentTaskId{get;set;} public List<string>? Tags{get;set;} }
public class UpdateTaskDto { public string Title{get;set;}=""; public string? Description{get;set;} public TaskStatus Status{get;set;} public TaskPriority Priority{get;set;} public DateTime? DueDate{get;set;} public decimal? EstimatedHours{get;set;} public Guid? AssignedToId{get;set;} public List<string>? Tags{get;set;} }
public class TaskFilterDto : PaginationDto { public string? Search{get;set;} public Guid? ProjectId{get;set;} public Guid? AssignedToId{get;set;} public TaskStatus? Status{get;set;} public TaskPriority? Priority{get;set;} public DateTime? DueDateFrom{get;set;} public DateTime? DueDateTo{get;set;} }

// ── TimeEntry ───────────────────────────────────────
public class TimeEntryDto { public Guid Id{get;set;} public Guid UserId{get;set;} public string UserName{get;set;}=""; public Guid ProjectId{get;set;} public string ProjectName{get;set;}=""; public Guid? TaskId{get;set;} public string? TaskTitle{get;set;} public string? Description{get;set;} public DateTime StartTime{get;set;} public DateTime? EndTime{get;set;} public decimal Duration{get;set;} public bool IsBillable{get;set;} public TimeEntryStatus Status{get;set;} public string? RejectionReason{get;set;} public DateTime CreatedAt{get;set;} }
public class CreateTimeEntryDto { public Guid ProjectId{get;set;} public Guid? TaskId{get;set;} public string? Description{get;set;} public DateTime StartTime{get;set;} public DateTime EndTime{get;set;} public bool IsBillable{get;set;}=true; }
public class StartTimerDto { public Guid ProjectId{get;set;} public Guid? TaskId{get;set;} public string? Description{get;set;} public bool IsBillable{get;set;}=true; }
public class UpdateTimeEntryDto { public Guid? ProjectId{get;set;} public Guid? TaskId{get;set;} public string? Description{get;set;} public DateTime? StartTime{get;set;} public DateTime? EndTime{get;set;} public bool IsBillable{get;set;}=true; }
public class TimeEntryFilterDto : PaginationDto { public Guid? UserId{get;set;} public Guid? ProjectId{get;set;} public Guid? TaskId{get;set;} public TimeEntryStatus? Status{get;set;} public DateTime? From{get;set;} public DateTime? To{get;set;} public bool? IsBillable{get;set;} }

// ── Report ──────────────────────────────────────────
public class DailyHoursDto { public DateTime Date{get;set;} public decimal Hours{get;set;} }
public class ProjectHoursDto { public Guid ProjectId{get;set;} public string ProjectName{get;set;}=""; public decimal Hours{get;set;} public string? Color{get;set;} }
public class UserHoursDto { public Guid UserId{get;set;} public string UserName{get;set;}=""; public decimal Hours{get;set;} }
public class TaskHoursDto { public Guid TaskId{get;set;} public string TaskTitle{get;set;}=""; public decimal Hours{get;set;} }
public class RecentActivityDto { public string Description{get;set;}=""; public DateTime Timestamp{get;set;} public string Type{get;set;}=""; }
public class ActiveTimerDto { public Guid Id{get;set;} public string ProjectName{get;set;}=""; public string? TaskTitle{get;set;} public string? Description{get;set;} public DateTime StartTime{get;set;} public decimal Duration{get;set;} }
public class UserReportDto { public Guid UserId{get;set;} public string UserName{get;set;}=""; public DateTime From{get;set;} public DateTime To{get;set;} public decimal TotalHours{get;set;} public decimal BillableHours{get;set;} public decimal NonBillableHours{get;set;} public List<DailyHoursDto> DailyBreakdown{get;set;}=new(); public List<ProjectHoursDto> ProjectBreakdown{get;set;}=new(); }
public class ProjectReportDto { public Guid ProjectId{get;set;} public string ProjectName{get;set;}=""; public DateTime From{get;set;} public DateTime To{get;set;} public decimal TotalHours{get;set;} public decimal BillableHours{get;set;} public List<UserHoursDto> UserBreakdown{get;set;}=new(); public List<TaskHoursDto> TaskBreakdown{get;set;}=new(); }
public class TeamReportDto { public DateTime From{get;set;} public DateTime To{get;set;} public decimal TotalHours{get;set;} public int ActiveUsers{get;set;} public int ActiveProjects{get;set;} public List<UserHoursDto> UserBreakdown{get;set;}=new(); public List<ProjectHoursDto> ProjectBreakdown{get;set;}=new(); }
public class DashboardDto { public decimal HoursThisWeek{get;set;} public decimal HoursThisMonth{get;set;} public int ActiveProjects{get;set;} public int OpenTasks{get;set;} public ActiveTimerDto? ActiveTimer{get;set;} public List<RecentActivityDto> RecentActivity{get;set;}=new(); public List<ProjectHoursDto> TopProjects{get;set;}=new(); }
public class AdminDashboardDto { public int TotalUsers{get;set;} public int ActiveUsers{get;set;} public int TotalProjects{get;set;} public int ActiveProjects{get;set;} public decimal TotalHoursThisMonth{get;set;} public int PendingApprovals{get;set;} public List<UserHoursDto> TopTrackers{get;set;}=new(); public List<ProjectHoursDto> TopProjects{get;set;}=new(); }
public class ExportRequestDto { public Guid? UserId{get;set;} public Guid? ProjectId{get;set;} public DateTime From{get;set;} public DateTime To{get;set;} public string Format{get;set;}="excel"; }
