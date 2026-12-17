namespace UserManagement.Data.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsDeleted { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshExpires { get; set; }
}
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsDeleted { get; set; }
    public List<Permission> Permissions { get; set; } = new();
}
public class Permission
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsDeleted { get; set; }
    public List<Role> Roles { get; set; } = new();
}
