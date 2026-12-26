using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;

namespace UserManagement.Repository;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext db;

    public RoleRepository(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<List<Role>> Read(string? name)
    {
        var query = db.Roles.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(x => x.Name.Contains(name));

        return await query.OrderBy(x => x.Id).ToListAsync();
    }

    public Task<Role?> Find(int id)
    {
        return db.Roles.Include(x => x.Permissions)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public Task<Role?> FindByName(string name)
    {
        return db.Roles.FirstOrDefaultAsync(x => x.Name == name);
    }

    public Task<bool> NameExists(string name, int excludeId = 0)
    {
        return db.Roles.IgnoreQueryFilters()
            .AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.Id != excludeId);
    }

    public void Add(Role role)
    {
        db.Roles.Add(role);
    }

    public async Task SaveChanges()
    {
        await db.SaveChangesAsync();
    }
}
