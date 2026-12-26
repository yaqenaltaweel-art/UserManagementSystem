using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;

namespace UserManagement.Repository;

public class PermissionRepository : IPermissionRepository
{
    private readonly AppDbContext db;

    public PermissionRepository(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<Permission>> Read(string? name)
    {
        var query = db.Permissions.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.Name.Contains(name));

        return await query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Permission?> Find(int id)
    {
        return db.Permissions.Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<List<Permission>> FindByIds(int[] ids)
    {
        return db.Permissions.Where(x => ids.Contains(x.Id)).ToListAsync();
    }

    public Task<bool> NameExists(string name, int excludeId = 0)
    {
        return db.Permissions.IgnoreQueryFilters()
            .AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.Id != excludeId);
    }

    public void Add(Permission permission)
    {
        db.Permissions.Add(permission);
    }

    public async Task SaveChanges()
    {
        await db.SaveChangesAsync();
    }
}
