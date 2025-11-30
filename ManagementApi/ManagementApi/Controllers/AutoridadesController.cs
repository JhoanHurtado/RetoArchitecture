using ManagementApi.DTOs;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

/// <summary>
/// Endpoints para la gestión de autoridades (organismos de socorro).
/// </summary>
[ApiController]
[Route("management/v1/autoridades")]
[Authorize(Policy = "AdminOnly")]
public class AutoridadesController : ControllerBase
{
    private readonly AutoridadService _service;

    public AutoridadesController(AutoridadService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene una lista de todas las autoridades.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutoridadResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene una autoridad por su ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AutoridadResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var autoridad = await _service.GetByIdAsync(id);
        if (autoridad == null) return NotFound();
        return Ok(autoridad);
    }

    /// <summary>
    /// Crea una nueva autoridad.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AutoridadResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateAutoridadDto dto)
    {
        var newAutoridad = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = newAutoridad.AutoridadId }, newAutoridad);
    }

    /// <summary>
    /// Actualiza una autoridad existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAutoridadDto dto)
    {
        var success = await _service.UpdateAsync(id, dto);
        return success ? NoContent() : NotFound();
    }

    /// <summary>
    /// Elimina una autoridad.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
