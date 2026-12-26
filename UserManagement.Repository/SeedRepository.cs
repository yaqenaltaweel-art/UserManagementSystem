using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;

namespace UserManagement.Repository;

public class SeedRepository : ISeedRepository
{
    private readonly AppDbContext db;

    public SeedRepository(AppDbContext db)
    {
        this.db = db;
    }

    public async Task EnsureCreated()
    {
        await db.Database.EnsureCreatedAsync();
    }

    public Task<bool> AdminExists()
    {
        return db.Roles.AnyAsync(x => x.Name == "Admin");
    }

    public async Task Save(Role admin, Role viewer, User user)
    {
        db.Roles.AddRange(admin, viewer);
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }
}
