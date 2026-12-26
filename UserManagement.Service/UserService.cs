using AutoMapper;
using Microsoft.AspNetCore.Identity;
using UserManagement.Data.Models;
using UserManagement.Repository;
using UserManagement.Service.DTOs;

namespace UserManagement.Service;

public class UserService
{
    private readonly IUserRepository users;
    private readonly IRoleRepository roles;
    private readonly IMapper mapper;
    private readonly IPasswordHasher<User> hasher;

    public UserService(IUserRepository users, IRoleRepository roles, IMapper mapper, IPasswordHasher<User> hasher)
    {
        this.users = users;
        this.roles = roles;
        this.mapper = mapper;
        this.hasher = hasher;
    }

    public async Task<List<UserDto>> Read(string? name, string? email, int? roleId)
    {
        var result = await users.Read(name?.Trim(), email?.Trim().ToLowerInvariant(), roleId);
        return mapper.Map<List<UserDto>>(result);
    }

    public async Task<UserDto> ReadById(int id)
    {
        return mapper.Map<UserDto>(await Find(id));
    }

    public async Task<UserDto> Create(CreateUserDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await users.EmailExists(email))
            throw new ServiceException(409, "Email already exists");

        if (await roles.Find(dto.RoleId) == null)
            throw new ServiceException(404, "Role not found");

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = email,
            RoleId = dto.RoleId
        };

        user.PasswordHash = hasher.HashPassword(user, dto.Password);
        users.Add(user);
        await users.SaveChanges();

        return mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> Update(int id, UpdateUserDto dto)
    {
        var user = await Find(id);
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await users.EmailExists(email, id))
            throw new ServiceException(409, "Email already exists");

        user.Name = dto.Name.Trim();
        user.Email = email;

        await users.SaveChanges();
        return mapper.Map<UserDto>(user);
    }

    public async Task Delete(int id)
    {
        var user = await Find(id);
        await ProtectAdmin(user);

        user.IsDeleted = true;
        user.RefreshTokenHash = null;
        user.RefreshExpires = null;

        await users.SaveChanges();
    }

    public async Task AssignRole(int id, int roleId)
    {
        var user = await Find(id);

        if (await roles.Find(roleId) == null)
            throw new ServiceException(404, "Role not found");

        if (user.RoleId != roleId)
            await ProtectAdmin(user);

        user.RoleId = roleId;
        await users.SaveChanges();
    }

    public async Task<string[]?> ReadPermissions(int id)
    {
        var user = await users.FindWithRole(id);

        if (user == null || user.Role == null || user.Role.IsDeleted)
            return null;

        return user.Role.Permissions
            .Where(x => !x.IsDeleted)
            .Select(x => x.Name)
            .ToArray();
    }

    private async Task<User> Find(int id)
    {
        return await users.Find(id)
            ?? throw new ServiceException(404, "User not found");
    }

    private async Task ProtectAdmin(User user)
    {
        var role = await roles.Find(user.RoleId);

        if (role?.Name == "Admin" && await users.CountByRole(user.RoleId) <= 1)
            throw new ServiceException(409, "Cannot remove the last admin");
    }
}
