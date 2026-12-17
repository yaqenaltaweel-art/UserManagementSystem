using FluentValidation;
using UserManagement.Service.DTOs;
namespace UserManagement.Service.Validators;
public class RegisterValidator : AbstractValidator<RegisterDto>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().Length(8, 128);
    }
}
public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}
public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Password).NotEmpty().Length(8, 128);
        RuleFor(x => x.RoleId).GreaterThan(0);
    }
}
public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(254);
    }
}
public class NameValidator : AbstractValidator<NameDto>
{
    public NameValidator() { RuleFor(x => x.Name).NotEmpty().MaximumLength(100); }
}
public class RefreshValidator : AbstractValidator<RefreshDto>
{
    public RefreshValidator() { RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(200); }
}
public class AssignRoleValidator : AbstractValidator<AssignRoleDto>
{
    public AssignRoleValidator() { RuleFor(x => x.RoleId).GreaterThan(0); }
}
public class AssignPermissionsValidator : AbstractValidator<AssignPermissionsDto>
{
    public AssignPermissionsValidator() { RuleFor(x => x.PermissionIds).NotNull(); RuleForEach(x => x.PermissionIds).GreaterThan(0); }
}
