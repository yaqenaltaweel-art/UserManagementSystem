using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using UserManagement.Data;
using UserManagement.Service;

namespace UserManagement.API;

public static class DependencyInjection
{
    public static IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();

        var jwtKey = configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ClockSkew = TimeSpan.Zero
            };

            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                    var identity = context.Principal?.Identity as ClaimsIdentity;
                    if (identity == null || !int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id))
                    {
                        context.Fail("Invalid user");
                        return;
                    }

                    var user = await db.Users.Include(x => x.Role).ThenInclude(x => x.Permissions)
                        .FirstOrDefaultAsync(x => x.Id == id);
                    if (user == null || user.Role.IsDeleted)
                    {
                        context.Fail("User is inactive");
                        return;
                    }

                    foreach (var permission in user.Role.Permissions)
                    {
                        if (!permission.IsDeleted)
                            identity.AddClaim(new Claim("Permission", permission.Name));
                    }
                }
            };
        });

        services.AddAuthorization(options =>
        {
            foreach (var name in SeedData.PermissionNames)
                options.AddPolicy(name, policy => policy.RequireAuthenticatedUser().RequireClaim("Permission", name));
        });

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "User Management API", Version = "v1" });
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            });
        });
        return services;
    }
}
