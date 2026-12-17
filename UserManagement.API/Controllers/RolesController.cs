using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Service;
using UserManagement.Service.DTOs;
namespace UserManagement.API.Controllers;
[ApiController]
[Route("api/roles")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly RoleService service;

    public RolesController(RoleService service)
    {
        this.service = service;
    }

    [HttpGet("read"), Authorize(Policy = "Roles.Read")]
    public async Task<IActionResult> ReadAll() => Ok(await service.ReadAll());
    [HttpGet("read/{id:int}"), Authorize(Policy = "Roles.Read")]
    public async Task<IActionResult> ReadById(int id) => Ok(await service.ReadById(id));
    [HttpGet("read-by-name"), Authorize(Policy = "Roles.Read")]
    public async Task<IActionResult> ReadByName(string name) => Ok(await service.ReadByName(name));
    [HttpPost("create"), Authorize(Policy = "Roles.Create")]
    public async Task<IActionResult> Create(NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var item = await service.Create(dto);
        return CreatedAtAction(nameof(ReadById), new { id = item.Id }, item);
    }
    [HttpPut("update/{id:int}"), Authorize(Policy = "Roles.Update")]
    public async Task<IActionResult> Update(int id, NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Update(id, dto));
    }
    [HttpDelete("delete/{id:int}"), Authorize(Policy = "Roles.Delete")]
    public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }

    [HttpGet("{id:int}/read-permissions"), Authorize(Policy = "Roles.Read")]
    public async Task<IActionResult> ReadPermissions(int id) => Ok(await service.ReadPermissions(id));
    [HttpPut("{id:int}/assign-permissions"), Authorize(Policy = "Roles.AssignPermissions")]
    public async Task<IActionResult> AssignPermissions(int id, AssignPermissionsDto dto, [FromServices] IValidator<AssignPermissionsDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        await service.AssignPermissions(id, dto.PermissionIds);
        return NoContent();
    }

}
