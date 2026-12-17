using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserManagement.Data;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;
namespace UserManagement.Service;
public class UserService
{
    private readonly AppDbContext db;
    private readonly IMapper mapper;
    private readonly IPasswordHasher<User> hasher;

    public UserService(AppDbContext db, IMapper mapper, IPasswordHasher<User> hasher)
    {
        this.db = db;
        this.mapper = mapper;
        this.hasher = hasher;
    }

    public async Task<List<UserDto>> ReadAll() => mapper.Map<List<UserDto>>(await db.Users.AsNoTracking().ToListAsync());
    public async Task<UserDto> ReadById(int id) => mapper.Map<UserDto>(await Find(id));
    public async Task<List<UserDto>> ReadByName(string name) => mapper.Map<List<UserDto>>(await db.Users.AsNoTracking().Where(x => x.Name.Contains(name)).ToListAsync());
    public async Task<UserDto> ReadByEmail(string email) => mapper.Map<UserDto>(await db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email.Trim().ToLowerInvariant()) ?? throw new ServiceException(404, "User not found"));
    public async Task<List<UserDto>> ReadByRole(int roleId) => mapper.Map<List<UserDto>>(await db.Users.AsNoTracking().Where(x => x.RoleId == roleId).ToListAsync());
    public async Task<UserDto> Create(CreateUserDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == email)) throw new ServiceException(409, "Email already exists");
        if (!await db.Roles.AnyAsync(x => x.Id == dto.RoleId)) throw new ServiceException(404, "Role not found");
        var user = new User { Name = dto.Name.Trim(), Email = email, RoleId = dto.RoleId };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return mapper.Map<UserDto>(user);
    }
    public async Task<UserDto> Update(int id, UpdateUserDto dto)
    {
        var user = await Find(id);
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.IgnoreQueryFilters().AnyAsync(x => x.Email == email && x.Id != id)) throw new ServiceException(409, "Email already exists");
        user.Name = dto.Name.Trim(); user.Email = email;
        await db.SaveChangesAsync();
        return mapper.Map<UserDto>(user);
    }
    public async Task Delete(int id)
    {
        var user = await Find(id);
        await ProtectAdmin(user);
        user.IsDeleted = true; user.RefreshTokenHash = null; user.RefreshExpires = null;
        await db.SaveChangesAsync();
    }
    public async Task AssignRole(int id, int roleId)
    {
        var user = await Find(id);
        if (!await db.Roles.AnyAsync(x => x.Id == roleId)) throw new ServiceException(404, "Role not found");
        if (user.RoleId != roleId) await ProtectAdmin(user);
        user.RoleId = roleId;
        await db.SaveChangesAsync();
    }
    private async Task<User> Find(int id) => await db.Users.FirstOrDefaultAsync(x => x.Id == id) ?? throw new ServiceException(404, "User not found");
    private async Task ProtectAdmin(User user)
    {
        if (await db.Roles.AnyAsync(x => x.Id == user.RoleId && x.Name == "Admin") && await db.Users.CountAsync(x => x.RoleId == user.RoleId) <= 1) throw new ServiceException(409, "Cannot remove the last admin");
    }
}
