using ManagementApi.DTOs;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

/// <summary>
/// Endpoints para la gestión de vehículos.
/// </summary>
[ApiController]
[Route("management/v1/vehiculos")]
[Authorize(Policy = "AdminOnly")]
public class VehiculosController : ControllerBase
{
    private readonly VehiculoService _service;

    public VehiculosController(VehiculoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene una lista de todos los vehículos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VehiculoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    /// <summary>
    /// Obtiene un vehículo por su ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(VehiculoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var vehiculo = await _service.GetByIdAsync(id);
        if (vehiculo == null) return NotFound();
        return Ok(vehiculo);
    }

    /// <summary>
    /// Crea un nuevo vehículo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(VehiculoResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateVehiculoDto dto)
    {
        var newVehiculo = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = newVehiculo.VehiculoId }, newVehiculo);
    }

    /// <summary>
    /// Actualiza un vehículo existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVehiculoDto dto)
    {
        var success = await _service.UpdateAsync(id, dto);
        return success ? NoContent() : NotFound();
    }

    /// <summary>
    /// Elimina un vehículo.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
