using ManagementApi.DTOs;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

/// <summary>
/// Endpoints para consultar los roles del sistema.
/// </summary>
[ApiController]
[Route("management/v1/roles")]
[Authorize(Policy = "AdminOnly")]
public class RolesController : ControllerBase
{
    private readonly RolService _service;

    public RolesController(RolService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene una lista de todos los roles disponibles en el sistema.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RolResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene un rol por su ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RolResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var rol = await _service.GetByIdAsync(id);
        if (rol == null) return NotFound();
        return Ok(rol);
    }
}
