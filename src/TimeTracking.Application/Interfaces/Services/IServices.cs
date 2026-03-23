using System.Security.Claims;
using TimeTracking.Application.DTOs.Auth;
using TimeTracking.Application.DTOs.Project;
using TimeTracking.Application.DTOs.Task;
using TimeTracking.Application.DTOs.TimeEntry;
using TimeTracking.Application.DTOs.User;
using TimeTracking.Application.DTOs.Report;
using TimeTracking.Application.DTOs;

namespace TimeTracking.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto);
    Task ForgotPasswordAsync(ForgotPasswordDto dto);
    Task ResetPasswordAsync(ResetPasswordDto dto);
    Task ChangePasswordAsync(Guid userId, ChangePasswordDto dto);
    Task LogoutAsync(Guid userId);
    Task<bool> VerifyEmailAsync(string userId, string token);
    Task ResendVerificationEmailAsync(string email);
}
public interface IUserService
{
    Task<UserDto> GetByIdAsync(Guid id);
    Task<PagedResultDto<UserDto>> GetAllAsync(UserFilterDto filter);
    Task<UserDto> UpdateProfileAsync(Guid id, UpdateProfileDto dto);
    Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto dto);
    Task DeleteUserAsync(Guid id);
    Task ActivateUserAsync(Guid id);
    Task DeactivateUserAsync(Guid id);
}
public interface IProjectService
{
    Task<ProjectDto> GetByIdAsync(Guid id);
    Task<PagedResultDto<ProjectDto>> GetAllAsync(ProjectFilterDto filter);
    Task<IEnumerable<ProjectDto>> GetUserProjectsAsync(Guid userId);
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectDto dto);
    Task DeleteAsync(Guid id);
    Task AddMemberAsync(Guid projectId, AddProjectMemberDto dto);
    Task RemoveMemberAsync(Guid projectId, Guid userId);
    Task<ProjectStatsDto> GetStatsAsync(Guid id);
}
public interface ITaskService
{
    Task<TaskDto> GetByIdAsync(Guid id);
    Task<PagedResultDto<TaskDto>> GetAllAsync(TaskFilterDto filter);
    Task<IEnumerable<TaskDto>> GetProjectTasksAsync(Guid projectId);
    Task<IEnumerable<TaskDto>> GetUserTasksAsync(Guid userId);
    Task<TaskDto> CreateAsync(CreateTaskDto dto);
    Task<TaskDto> UpdateAsync(Guid id, UpdateTaskDto dto);
    Task DeleteAsync(Guid id);
    Task<TaskDto> ChangeStatusAsync(Guid id, Domain.Enums.TaskStatus status);
    Task AssignTaskAsync(Guid id, Guid userId);
}
public interface ITimeEntryService
{
    Task<TimeEntryDto> GetByIdAsync(Guid id);
    Task<PagedResultDto<TimeEntryDto>> GetAllAsync(TimeEntryFilterDto filter);
    Task<IEnumerable<TimeEntryDto>> GetUserEntriesAsync(Guid userId, DateTime? from, DateTime? to);
    Task<TimeEntryDto> CreateManualAsync(CreateTimeEntryDto dto);
    Task<TimeEntryDto> StartTimerAsync(StartTimerDto dto, Guid userId);
    Task<TimeEntryDto> StopTimerAsync(Guid entryId, Guid userId);
    Task<TimeEntryDto> UpdateAsync(Guid id, UpdateTimeEntryDto dto);
    Task DeleteAsync(Guid id);
    Task SubmitForApprovalAsync(Guid id, Guid userId);
    Task ApproveAsync(Guid id, Guid approverId);
    Task RejectAsync(Guid id, Guid approverId, string reason);
    Task<TimeEntryDto?> GetActiveTimerAsync(Guid userId);
}
public interface IReportService
{
    Task<UserReportDto> GetUserReportAsync(Guid userId, DateTime from, DateTime to);
    Task<ProjectReportDto> GetProjectReportAsync(Guid projectId, DateTime from, DateTime to);
    Task<TeamReportDto> GetTeamReportAsync(DateTime from, DateTime to);
    Task<DashboardDto> GetDashboardAsync(Guid userId);
    Task<AdminDashboardDto> GetAdminDashboardAsync();
}
public interface IEmailService
{
    Task SendWelcomeEmailAsync(string email, string firstName);
    Task SendPasswordResetEmailAsync(string email, string resetToken, string firstName);
    Task SendEmailVerificationAsync(string email, string verificationToken, string firstName);
    Task SendTimeEntryApprovedEmailAsync(string email, string entryDescription);
    Task SendTimeEntryRejectedEmailAsync(string email, string entryDescription, string reason);
}
public interface ITokenService
{
    string GenerateAccessToken(Guid userId, string email, string firstName, string lastName, string role, IList<string> roles);
    string GenerateRefreshToken();
    Task<string> GeneratePasswordResetTokenAsync(string email);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
