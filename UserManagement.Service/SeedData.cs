using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using UserManagement.Repository;
using UserManagement.Data.Models;
namespace UserManagement.Service;
public class SeedData
{
    private readonly ISeedRepository repository;
    private readonly IPasswordHasher<User> hasher;
    private readonly IConfiguration configuration;

    public SeedData(ISeedRepository repository, IPasswordHasher<User> hasher, IConfiguration configuration)
    {
        this.repository = repository;
        this.hasher = hasher;
        this.configuration = configuration;
    }

    public static readonly string[] PermissionNames = ["Users.Read", "Users.Create", "Users.Update", "Users.Delete", "Users.AssignRole", "Roles.Read", "Roles.Create", "Roles.Update", "Roles.Delete", "Roles.AssignPermissions", "Permissions.Read", "Permissions.Create", "Permissions.Update", "Permissions.Delete"];
    public async Task Initialize()
    {
        await repository.EnsureCreated();
        if (await repository.AdminExists()) return;
        var permissions = PermissionNames.Select(x => new Permission { Name = x }).ToList();
        var admin = new Role { Name = "Admin", Permissions = permissions.ToList() };
        var viewer = new Role { Name = "Viewer", Permissions = permissions.Where(x => x.Name == "Users.Read").ToList() };
        var user = new User { Name = "Admin", Email = "admin@example.com", Role = admin };
        var password = configuration["Seed:AdminPassword"] ?? throw new InvalidOperationException("Seed admin password is required");
        user.PasswordHash = hasher.HashPassword(user, password);
        await repository.Save(admin, viewer, user);
    }
}
