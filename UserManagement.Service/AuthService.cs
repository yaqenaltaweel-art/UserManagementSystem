using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using UserManagement.Data.Models;
using UserManagement.Repository;
using UserManagement.Service.DTOs;

namespace UserManagement.Service;

public class AuthService
{
    private readonly IUserRepository repository;
    private readonly IRoleRepository roles;
    private readonly IPasswordHasher<User> hasher;
    private readonly ITokenService tokens;
    private readonly UserService users;
    private readonly IConfiguration configuration;

    public AuthService(IUserRepository repository, IRoleRepository roles, IPasswordHasher<User> hasher,
        ITokenService tokens, UserService users, IConfiguration configuration)
    {
        this.repository = repository;
        this.roles = roles;
        this.hasher = hasher;
        this.tokens = tokens;
        this.users = users;
        this.configuration = configuration;
    }

    public async Task Register(RegisterDto dto)
    {
        var role = await roles.FindByName("Viewer")
            ?? throw new ServiceException(404, "Role not found");

        await users.Create(new CreateUserDto(dto.Name, dto.Email, dto.Password, role.Id));
    }

    public async Task<TokenDto> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await repository.FindByEmail(email);

        if (user == null)
            throw new ServiceException(401, "Invalid credentials");

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new ServiceException(401, "Invalid credentials");

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
            user.PasswordHash = hasher.HashPassword(user, dto.Password);

        var refresh = tokens.GenerateRefreshToken();
        user.RefreshTokenHash = tokens.HashToken(refresh);
        user.RefreshExpires = DateTime.UtcNow.AddDays(
            configuration.GetValue<int>("Jwt:RefreshTokenDays"));

        await repository.SaveChanges();
        return new TokenDto(tokens.GenerateAccessToken(user), refresh);
    }

    public async Task<TokenDto> Refresh(RefreshDto dto)
    {
        var hash = tokens.HashToken(dto.RefreshToken);
        var now = DateTime.UtcNow;

        var user = await repository.FindByRefreshToken(hash, now);

        if (user == null)
            throw new ServiceException(401, "Invalid refresh token");

        var refresh = tokens.GenerateRefreshToken();
        var newHash = tokens.HashToken(refresh);
        var expiry = now.AddDays(configuration.GetValue<int>("Jwt:RefreshTokenDays"));

        var changed = await repository.RotateRefreshToken(user.Id, hash, newHash, now, expiry);

        if (changed == 0)
            throw new ServiceException(401, "Invalid refresh token");

        return new TokenDto(tokens.GenerateAccessToken(user), refresh);
    }
}
