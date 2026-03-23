using TimeTracking.Domain.Enums;

namespace TimeTracking.Application.DTOs.User;

public class UserDto { public Guid Id { get; set; } public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public string FullName { get; set; } = ""; public string Email { get; set; } = ""; public string? PhoneNumber { get; set; } public UserRole Role { get; set; } public string? Department { get; set; } public string? Position { get; set; } public decimal HourlyRate { get; set; } public string? ProfilePictureUrl { get; set; } public bool IsActive { get; set; } public DateTime CreatedAt { get; set; } }
public class UpdateProfileDto { public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public string? PhoneNumber { get; set; } public string? Department { get; set; } public string? Position { get; set; } }
public class UpdateUserDto { public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public string Email { get; set; } = ""; public string? PhoneNumber { get; set; } public UserRole Role { get; set; } public string? Department { get; set; } public string? Position { get; set; } public decimal HourlyRate { get; set; } public bool IsActive { get; set; } }
public class UserFilterDto : PaginationDto { public string? Search { get; set; } public UserRole? Role { get; set; } public string? Department { get; set; } public bool? IsActive { get; set; } }
