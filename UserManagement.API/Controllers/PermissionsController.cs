using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Service;
using UserManagement.Service.DTOs;
namespace UserManagement.API.Controllers;
[ApiController]
[Route("api/permissions")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly PermissionService service;

    public PermissionsController(PermissionService service)
    {
        this.service = service;
    }

    [HttpGet("read"), Authorize(Policy = "Permissions.Read")]
    public async Task<IActionResult> ReadAll() => Ok(await service.ReadAll());
    [HttpGet("read/{id:int}"), Authorize(Policy = "Permissions.Read")]
    public async Task<IActionResult> ReadById(int id) => Ok(await service.ReadById(id));
    [HttpGet("read-by-name"), Authorize(Policy = "Permissions.Read")]
    public async Task<IActionResult> ReadByName(string name) => Ok(await service.ReadByName(name));
    [HttpPost("create"), Authorize(Policy = "Permissions.Create")]
    public async Task<IActionResult> Create(NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var item = await service.Create(dto);
        return CreatedAtAction(nameof(ReadById), new { id = item.Id }, item);
    }
    [HttpPut("update/{id:int}"), Authorize(Policy = "Permissions.Update")]
    public async Task<IActionResult> Update(int id, NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Update(id, dto));
    }
    [HttpDelete("delete/{id:int}"), Authorize(Policy = "Permissions.Delete")]
    public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }

}
