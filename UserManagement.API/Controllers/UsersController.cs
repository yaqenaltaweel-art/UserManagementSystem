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

    [HttpGet("read"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadAll() => Ok(await service.ReadAll());
    [HttpGet("read/{id:int}"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadById(int id) => Ok(await service.ReadById(id));
    [HttpGet("read-by-name"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadByName(string name) => Ok(await service.ReadByName(name));
    [HttpPost("create"), Authorize(Policy = "Users.Create"), Authorize(Policy = "Users.AssignRole")]
    public async Task<IActionResult> Create(CreateUserDto dto, [FromServices] IValidator<CreateUserDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var item = await service.Create(dto);
        return CreatedAtAction(nameof(ReadById), new { id = item.Id }, item);
    }
    [HttpPut("update/{id:int}"), Authorize(Policy = "Users.Update")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto, [FromServices] IValidator<UpdateUserDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Update(id, dto));
    }
    [HttpDelete("delete/{id:int}"), Authorize(Policy = "Users.Delete")]
    public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }

    [HttpGet("read-by-email"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadByEmail(string email) => Ok(await service.ReadByEmail(email));
    [HttpGet("read-by-role/{roleId:int}"), Authorize(Policy = "Users.Read")]
    public async Task<IActionResult> ReadByRole(int roleId) => Ok(await service.ReadByRole(roleId));
    [HttpPut("{id:int}/assign-role"), Authorize(Policy = "Users.AssignRole")]
    public async Task<IActionResult> AssignRole(int id, AssignRoleDto dto, [FromServices] IValidator<AssignRoleDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        await service.AssignRole(id, dto.RoleId);
        return NoContent();
    }

}
