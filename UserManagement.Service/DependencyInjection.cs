using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;
using UserManagement.Service.Validators;
namespace UserManagement.Service;
public static class DependencyInjection
{
    public static IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAutoMapper(cfg => { var key = configuration["AutoMapper:LicenseKey"]; if (!string.IsNullOrWhiteSpace(key)) cfg.LicenseKey = key; }, typeof(MappingProfile));
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<RoleService>();
        services.AddScoped<PermissionService>();
        services.AddScoped<SeedData>();
        services.AddScoped<IValidator<RegisterDto>, RegisterValidator>();
        services.AddScoped<IValidator<LoginDto>, LoginValidator>();
        services.AddScoped<IValidator<CreateUserDto>, CreateUserValidator>();
        services.AddScoped<IValidator<UpdateUserDto>, UpdateUserValidator>();
        services.AddScoped<IValidator<NameDto>, NameValidator>();
        services.AddScoped<IValidator<RefreshDto>, RefreshValidator>();
        services.AddScoped<IValidator<AssignRoleDto>, AssignRoleValidator>();
        services.AddScoped<IValidator<AssignPermissionsDto>, AssignPermissionsValidator>();
        return services;
    }
}
