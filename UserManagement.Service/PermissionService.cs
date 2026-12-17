using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;
namespace UserManagement.Service;
public class PermissionService
{
    private readonly AppDbContext db;
    private readonly IMapper mapper;

    public PermissionService(AppDbContext db, IMapper mapper)
    {
        this.db = db;
        this.mapper = mapper;
    }

    public async Task<List<ItemDto>> ReadAll() => mapper.Map<List<ItemDto>>(await db.Permissions.ToListAsync());
    public async Task<ItemDto> ReadById(int id) => mapper.Map<ItemDto>(await Find(id));
    public async Task<List<ItemDto>> ReadByName(string name) => mapper.Map<List<ItemDto>>(await db.Permissions.Where(x => x.Name.Contains(name)).ToListAsync());
    public async Task<ItemDto> Create(NameDto dto)
    {
        var name = dto.Name.Trim(); await CheckName(name, 0);
        var permission = new Permission { Name = name }; db.Permissions.Add(permission); await db.SaveChangesAsync(); return mapper.Map<ItemDto>(permission);
    }
    public async Task<ItemDto> Update(int id, NameDto dto)
    {
        var permission = await Find(id); Protect(permission); var name = dto.Name.Trim(); await CheckName(name, id);
        permission.Name = name; await db.SaveChangesAsync(); return mapper.Map<ItemDto>(permission);
    }
    public async Task Delete(int id)
    {
        var permission = await Find(id); Protect(permission); permission.IsDeleted = true; permission.Roles.Clear(); await db.SaveChangesAsync();
    }
    private async Task<Permission> Find(int id) => await db.Permissions.Include(x => x.Roles).FirstOrDefaultAsync(x => x.Id == id) ?? throw new ServiceException(404, "Permission not found");
    private static void Protect(Permission permission) { if (SeedData.PermissionNames.Contains(permission.Name)) throw new ServiceException(409, "Seed permissions are protected"); }
    private async Task CheckName(string name, int id)
    {
        if (await db.Permissions.IgnoreQueryFilters().AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.Id != id)) throw new ServiceException(409, "Permission already exists");
    }
}
