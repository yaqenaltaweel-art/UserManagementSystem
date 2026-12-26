using AutoMapper;
using UserManagement.Data.Models;
using UserManagement.Repository;
using UserManagement.Service.DTOs;

namespace UserManagement.Service;

public class RoleService
{
    private readonly IRoleRepository roles;
    private readonly IUserRepository users;
    private readonly IPermissionRepository permissions;
    private readonly IMapper mapper;

    public RoleService(IRoleRepository roles, IUserRepository users, IPermissionRepository permissions, IMapper mapper)
    {
        this.roles = roles;
        this.users = users;
        this.permissions = permissions;
        this.mapper = mapper;
    }

    public async Task<List<ItemDto>> Read(string? name)
    {
        return mapper.Map<List<ItemDto>>(await roles.Read(name?.Trim()));
    }

    public async Task<ItemDto> ReadById(int id)
    {
        return mapper.Map<ItemDto>(await Find(id));
    }

    public async Task<List<ItemDto>> ReadPermissions(int id)
    {
        return mapper.Map<List<ItemDto>>((await Find(id)).Permissions);
    }

    public async Task<ItemDto> Create(NameDto dto)
    {
        var name = dto.Name.Trim();
        await CheckName(name, 0);

        var role = new Role { Name = name };
        roles.Add(role);
        await roles.SaveChanges();
        return mapper.Map<ItemDto>(role);
    }

    public async Task<ItemDto> Update(int id, NameDto dto)
    {
        var role = await Find(id);
        Protect(role);

        var name = dto.Name.Trim();
        await CheckName(name, id);

        role.Name = name;
        await roles.SaveChanges();
        return mapper.Map<ItemDto>(role);
    }

    public async Task Delete(int id)
    {
        var role = await Find(id);
        Protect(role);

        if (await users.CountByRole(id) > 0)
            throw new ServiceException(409, "Role is assigned to users");

        role.IsDeleted = true;
        role.Permissions.Clear();
        await roles.SaveChanges();
    }

    public async Task AssignPermissions(int id, int[] permissionIds)
    {
        var role = await Find(id);
        Protect(role);

        var ids = permissionIds.Distinct().ToArray();
        var items = await permissions.FindByIds(ids);

        if (items.Count != ids.Length)
            throw new ServiceException(404, "Permission not found");

        role.Permissions.Clear();
        role.Permissions.AddRange(items);
        await roles.SaveChanges();
    }

    private async Task<Role> Find(int id)
    {
        return await roles.Find(id)
            ?? throw new ServiceException(404, "Role not found");
    }

    private static void Protect(Role role)
    {
        if (role.Name is "Admin" or "Viewer")
            throw new ServiceException(409, "Seed roles are protected");
    }

    private async Task CheckName(string name, int id)
    {
        if (await roles.NameExists(name, id))
            throw new ServiceException(409, "Role already exists");
    }
}
