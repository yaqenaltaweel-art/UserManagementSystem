using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserManagement.Data;
using UserManagement.Data.Models;
namespace UserManagement.Service;
public class SeedData
{
    private readonly AppDbContext db;
    private readonly IPasswordHasher<User> hasher;
    private readonly IConfiguration configuration;

    public SeedData(AppDbContext db, IPasswordHasher<User> hasher, IConfiguration configuration)
    {
        this.db = db;
        this.hasher = hasher;
        this.configuration = configuration;
    }

    public static readonly string[] PermissionNames = ["Users.Read", "Users.Create", "Users.Update", "Users.Delete", "Users.AssignRole", "Roles.Read", "Roles.Create", "Roles.Update", "Roles.Delete", "Roles.AssignPermissions", "Permissions.Read", "Permissions.Create", "Permissions.Update", "Permissions.Delete"];
    public async Task Initialize()
    {
        await db.Database.EnsureCreatedAsync();
        if (await db.Roles.AnyAsync(x => x.Name == "Admin")) return;
        var permissions = PermissionNames.Select(x => new Permission { Name = x }).ToList();
        var admin = new Role { Name = "Admin", Permissions = permissions.ToList() };
        var viewer = new Role { Name = "Viewer", Permissions = permissions.Where(x => x.Name == "Users.Read").ToList() };
        db.Roles.AddRange(admin, viewer);
        var user = new User { Name = "Admin", Email = "admin@example.com", Role = admin };
        var password = configuration["Seed:AdminPassword"] ?? throw new InvalidOperationException("Seed admin password is required");
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
