using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;
namespace UserManagement.Service;
public class RoleService
{
    private readonly AppDbContext db;
    private readonly IMapper mapper;

    public RoleService(AppDbContext db, IMapper mapper)
    {
        this.db = db;
        this.mapper = mapper;
    }

    public async Task<List<ItemDto>> ReadAll() => mapper.Map<List<ItemDto>>(await db.Roles.ToListAsync());
    public async Task<ItemDto> ReadById(int id) => mapper.Map<ItemDto>(await Find(id));
    public async Task<List<ItemDto>> ReadByName(string name) => mapper.Map<List<ItemDto>>(await db.Roles.Where(x => x.Name.Contains(name)).ToListAsync());
    public async Task<List<ItemDto>> ReadPermissions(int id) => mapper.Map<List<ItemDto>>((await Find(id)).Permissions);
    public async Task<ItemDto> Create(NameDto dto)
    {
        var name = dto.Name.Trim();
        await CheckName(name, 0);
        var role = new Role { Name = name }; db.Roles.Add(role); await db.SaveChangesAsync(); return mapper.Map<ItemDto>(role);
    }
    public async Task<ItemDto> Update(int id, NameDto dto)
    {
        var role = await Find(id); Protect(role); var name = dto.Name.Trim(); await CheckName(name, id);
        role.Name = name; await db.SaveChangesAsync(); return mapper.Map<ItemDto>(role);
    }
    public async Task Delete(int id)
    {
        var role = await Find(id); Protect(role);
        if (await db.Users.AnyAsync(x => x.RoleId == id)) throw new ServiceException(409, "Role is assigned to users");
        role.IsDeleted = true; role.Permissions.Clear(); await db.SaveChangesAsync();
    }
    public async Task AssignPermissions(int id, int[] permissionIds)
    {
        var role = await Find(id); Protect(role);
        var ids = permissionIds.Distinct().ToArray();
        var permissions = await db.Permissions.Where(x => ids.Contains(x.Id)).ToListAsync();
        if (permissions.Count != ids.Length) throw new ServiceException(404, "Permission not found");
        role.Permissions.Clear(); role.Permissions.AddRange(permissions); await db.SaveChangesAsync();
    }
    private async Task<Role> Find(int id) => await db.Roles.Include(x => x.Permissions).FirstOrDefaultAsync(x => x.Id == id) ?? throw new ServiceException(404, "Role not found");
    private static void Protect(Role role) { if (role.Name is "Admin" or "Viewer") throw new ServiceException(409, "Seed roles are protected"); }
    private async Task CheckName(string name, int id)
    {
        if (await db.Roles.IgnoreQueryFilters().AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.Id != id)) throw new ServiceException(409, "Role already exists");
    }
}
