using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using UserManagement.Data;
using UserManagement.Data.Models;
using UserManagement.Service.DTOs;

namespace UserManagement.Service;

public class AuthService
{
    private readonly AppDbContext db;
    private readonly IPasswordHasher<User> hasher;
    private readonly ITokenService tokens;
    private readonly UserService users;
    private readonly IConfiguration configuration;

    public AuthService(
        AppDbContext db,
        IPasswordHasher<User> hasher,
        ITokenService tokens,
        UserService users,
        IConfiguration configuration)
    {
        this.db = db;
        this.hasher = hasher;
        this.tokens = tokens;
        this.users = users;
        this.configuration = configuration;
    }

    public async Task Register(RegisterDto dto)
    {
        var role = await db.Roles.SingleAsync(
            x => x.Name == "Viewer");

        await users.Create(new CreateUserDto(
            dto.Name, dto.Email, dto.Password, role.Id));
    }

    public async Task<TokenDto> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(
            x => x.Email == email);

        if (user == null)
            throw new ServiceException(401, "Invalid credentials");

        var result = hasher.VerifyHashedPassword(
            user, user.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new ServiceException(401, "Invalid credentials");

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, dto.Password);

        var refresh = tokens.GenerateRefreshToken();

        user.RefreshTokenHash = tokens.HashToken(refresh);

        user.RefreshExpires = DateTime.UtcNow.AddDays(
            configuration.GetValue<int>("Jwt:RefreshTokenDays"));

        await db.SaveChangesAsync();

        return new TokenDto(
            tokens.GenerateAccessToken(user), refresh);
    }

    public async Task<TokenDto> Refresh(RefreshDto dto)
    {
        var hash = tokens.HashToken(dto.RefreshToken);

        var now = DateTime.UtcNow;

        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.RefreshTokenHash == hash &&
                x.RefreshExpires > now);

        if (user == null)
            throw new ServiceException(401, "Invalid refresh token");

        var refresh = tokens.GenerateRefreshToken();

        var newHash = tokens.HashToken(refresh);

        var expiry = now.AddDays(
            configuration.GetValue<int>("Jwt:RefreshTokenDays"));

        var changed = await db.Users
            .Where(x => x.Id == user.Id &&
                x.RefreshTokenHash == hash &&
                x.RefreshExpires > now)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RefreshTokenHash, newHash)
                .SetProperty(x => x.RefreshExpires, expiry));

        if (changed == 0)
            throw new ServiceException(401, "Invalid refresh token");

        return new TokenDto(
            tokens.GenerateAccessToken(user), refresh);
    }
}
