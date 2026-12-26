using AutoMapper;
using UserManagement.Data.Models;
using UserManagement.Repository;
using UserManagement.Service.DTOs;

namespace UserManagement.Service;

public class PermissionService
{
    private readonly IPermissionRepository permissions;
    private readonly IMapper mapper;

    public PermissionService(IPermissionRepository permissions, IMapper mapper)
    {
        this.permissions = permissions;
        this.mapper = mapper;
    }

    public async Task<List<ItemDto>> Read(string? name)
    {
        return mapper.Map<List<ItemDto>>(await permissions.Read(name?.Trim()));
    }

    public async Task<ItemDto> ReadById(int id)
    {
        return mapper.Map<ItemDto>(await Find(id));
    }

    public async Task<ItemDto> Create(NameDto dto)
    {
        var name = dto.Name.Trim();
        await CheckName(name, 0);

        var permission = new Permission { Name = name };
        permissions.Add(permission);
        await permissions.SaveChanges();
        return mapper.Map<ItemDto>(permission);
    }

    public async Task<ItemDto> Update(int id, NameDto dto)
    {
        var permission = await Find(id);
        Protect(permission);

        var name = dto.Name.Trim();
        await CheckName(name, id);

        permission.Name = name;
        await permissions.SaveChanges();
        return mapper.Map<ItemDto>(permission);
    }

    public async Task Delete(int id)
    {
        var permission = await Find(id);
        Protect(permission);

        permission.IsDeleted = true;
        permission.Roles.Clear();
        await permissions.SaveChanges();
    }

    private async Task<Permission> Find(int id)
    {
        return await permissions.Find(id)
            ?? throw new ServiceException(404, "Permission not found");
    }

    private static void Protect(Permission permission)
    {
        if (SeedData.PermissionNames.Contains(permission.Name))
            throw new ServiceException(409, "Seed permissions are protected");
    }

    private async Task CheckName(string name, int id)
    {
        if (await permissions.NameExists(name, id))
            throw new ServiceException(409, "Permission already exists");
    }
}
