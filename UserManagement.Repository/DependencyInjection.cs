using Microsoft.Extensions.DependencyInjection;

namespace UserManagement.Repository;

public static class DependencyInjection
{
    public static IServiceCollection RegisterServices(IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<ISeedRepository, SeedRepository>();
        return services;
    }
}
