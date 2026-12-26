using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Service;
using UserManagement.Service.DTOs;
namespace UserManagement.API.Controllers;
[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly UserService service;

    public UsersController(UserService service)
    {
        this.service = service;
    }

    [HttpGet, Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> Read([FromQuery] string? name = null, [FromQuery] string? email = null, [FromQuery] int? roleId = null)
        => Ok(await service.Read(name, email, roleId));
    [HttpGet("{id:int}"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadById(int id) => Ok(await service.ReadById(id));
    [HttpPost, Authorize(Policy = "Users.Create"), Authorize(Policy = "Users.AssignRole")]
    public async Task<IActionResult> Create(CreateUserDto dto, [FromServices] IValidator<CreateUserDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var item = await service.Create(dto);
        return CreatedAtAction(nameof(ReadById), new { id = item.Id }, item);
    }
    [HttpPut("{id:int}"), Authorize(Policy = "Users.Update")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto, [FromServices] IValidator<UpdateUserDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Update(id, dto));
    }
    [HttpDelete("{id:int}"), Authorize(Policy = "Users.Delete")]
    public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }

    [HttpPut("{id:int}/role"), Authorize(Policy = "Users.AssignRole")]
    public async Task<IActionResult> AssignRole(int id, AssignRoleDto dto, [FromServices] IValidator<AssignRoleDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        await service.AssignRole(id, dto.RoleId);
        return NoContent();
    }

}
