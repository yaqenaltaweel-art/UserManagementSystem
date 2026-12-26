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

    [HttpGet, Authorize(Policy = "Permissions.Read")]
    public async Task<IActionResult> Read([FromQuery] string? name = null) => Ok(await service.Read(name));
    [HttpGet("{id:int}"), Authorize(Policy = "Permissions.Read")]
    public async Task<IActionResult> ReadById(int id) => Ok(await service.ReadById(id));
    [HttpPost, Authorize(Policy = "Permissions.Create")]
    public async Task<IActionResult> Create(NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        var item = await service.Create(dto);
        return CreatedAtAction(nameof(ReadById), new { id = item.Id }, item);
    }
    [HttpPut("{id:int}"), Authorize(Policy = "Permissions.Update")]
    public async Task<IActionResult> Update(int id, NameDto dto, [FromServices] IValidator<NameDto> validator)
    {
        var validation = await validator.ValidateAsync(dto);
        if (!validation.IsValid)
            return BadRequest(validation.ToDictionary());

        return Ok(await service.Update(id, dto));
    }
    [HttpDelete("{id:int}"), Authorize(Policy = "Permissions.Delete")]
    public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }

}
