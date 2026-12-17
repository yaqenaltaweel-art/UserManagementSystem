using Microsoft.EntityFrameworkCore;
using UserManagement.Data.Models;
namespace UserManagement.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        builder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Permission>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<User>().HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Role>().HasMany(x => x.Permissions).WithMany(x => x.Roles);
        builder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<Role>().HasQueryFilter(x => !x.IsDeleted);
        builder.Entity<Permission>().HasQueryFilter(x => !x.IsDeleted);
    }
}
