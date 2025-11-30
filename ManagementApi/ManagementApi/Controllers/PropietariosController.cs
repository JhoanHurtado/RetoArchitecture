using ManagementApi.DTOs;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

/// <summary>
/// Endpoints para la gestión de propietarios de vehículos.
/// </summary>
[ApiController]
[Route("management/v1/propietarios")]
[Authorize(Policy = "AdminOnly")]
public class PropietariosController : ControllerBase
{
    private readonly PropietarioService _service;

    public PropietariosController(PropietarioService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene una lista de todos los propietarios.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PropietarioResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene un propietario por su ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PropietarioResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var propietario = await _service.GetByIdAsync(id);
        if (propietario == null) return NotFound();
        return Ok(propietario);
    }

    /// <summary>
    /// Crea un nuevo propietario.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PropietarioResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreatePropietarioDto dto)
    {
        var newPropietario = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = newPropietario.PropietarioId }, newPropietario);
    }

    /// <summary>
    /// Actualiza un propietario existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePropietarioDto dto)
    {
        var success = await _service.UpdateAsync(id, dto);
        return success ? NoContent() : NotFound();
    }

    /// <summary>
    /// Elimina un propietario.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
