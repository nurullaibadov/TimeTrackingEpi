using FluentValidation;
using TimeTracking.Application.DTOs;
namespace TimeTracking.Application.Validators;
public class LoginValidator : AbstractValidator<LoginDto> { public LoginValidator() { RuleFor(x=>x.Email).NotEmpty().EmailAddress(); RuleFor(x=>x.Password).NotEmpty().MinimumLength(6); } }
public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x=>x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x=>x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x=>x.Email).NotEmpty().EmailAddress();
        RuleFor(x=>x.Password).NotEmpty().MinimumLength(8).Matches("[A-Z]").WithMessage("Must contain uppercase.").Matches("[a-z]").WithMessage("Must contain lowercase.").Matches("[0-9]").WithMessage("Must contain digit.");
        RuleFor(x=>x.ConfirmPassword).Equal(x=>x.Password).WithMessage("Passwords must match.");
    }
}
public class CreateProjectValidator : AbstractValidator<CreateProjectDto> { public CreateProjectValidator() { RuleFor(x=>x.Name).NotEmpty().MaximumLength(100); } }
public class CreateTaskValidator : AbstractValidator<CreateTaskDto> { public CreateTaskValidator() { RuleFor(x=>x.Title).NotEmpty().MaximumLength(200); RuleFor(x=>x.ProjectId).NotEmpty(); } }
public class CreateTimeEntryValidator : AbstractValidator<CreateTimeEntryDto> { public CreateTimeEntryValidator() { RuleFor(x=>x.ProjectId).NotEmpty(); RuleFor(x=>x.StartTime).NotEmpty().LessThan(x=>x.EndTime); } }
