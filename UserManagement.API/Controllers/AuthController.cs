using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Service;
using UserManagement.Service.DTOs;
namespace UserManagement.API.Controllers;
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AuthService service;

    public AuthController(AuthService service)
    {
        this.service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto, [FromServices] IValidator<RegisterDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        await service.Register(dto);
        return StatusCode(201);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto, [FromServices] IValidator<LoginDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Login(dto));
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshDto dto, [FromServices] IValidator<RefreshDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Refresh(dto));
    }
}
