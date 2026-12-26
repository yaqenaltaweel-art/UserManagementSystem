using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;

namespace UserManagement.Repository;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext db;

    public UserRepository(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<User>> Read(string? name, string? email, int? roleId)
    {
        var query = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.Name.Contains(name));

        if (!string.IsNullOrWhiteSpace(email))
            query = query.Where(x => x.Email == email);

        if (roleId.HasValue)
            query = query.Where(x => x.RoleId == roleId.Value);

        return await query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<User?> Find(int id)
    {
        return db.Users.FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<User?> FindByEmail(string email)
    {
        return db.Users.FirstOrDefaultAsync(x => x.Email == email);
    }

    public Task<User?> FindWithRole(int id)
    {
        return db.Users.AsNoTracking()
            .Include(x => x.Role)
            .ThenInclude(x => x.Permissions)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<User?> FindByRefreshToken(string hash, DateTime now)
    {
        return db.Users.AsNoTracking().FirstOrDefaultAsync(
            x => x.RefreshTokenHash == hash && x.RefreshExpires > now);
    }

    public Task<bool> EmailExists(string email, int excludeId = 0)
    {
        return db.Users.IgnoreQueryFilters()
            .AnyAsync(x => x.Email == email && x.Id != excludeId);
    }

    public Task<int> CountByRole(int roleId)
    {
        return db.Users.CountAsync(x => x.RoleId == roleId);
    }

    public Task<int> RotateRefreshToken(int id, string oldHash, string newHash, DateTime now, DateTime expiry)
    {
        return db.Users
            .Where(x => x.Id == id && x.RefreshTokenHash == oldHash && x.RefreshExpires > now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RefreshTokenHash, newHash)
                .SetProperty(x => x.RefreshExpires, expiry));
    }

    public void Add(User user)
    {
        db.Users.Add(user);
    }

    public async Task SaveChanges()
    {
        await db.SaveChangesAsync();
    }
}
