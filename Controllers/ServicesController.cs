using ExamBackend.DTOs;
using ExamBackend.Models;
using ExamBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExamBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceCatalogService _serviceCatalog;

    public ServicesController(IServiceCatalogService serviceCatalog)
    {
        _serviceCatalog = serviceCatalog;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Service>>> GetServices(
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortDir = "asc",
        [FromQuery] string? search = null,
        [FromQuery] bool? onlyActive = null)
    {
        var services = await _serviceCatalog.GetServicesAsync(sortBy, sortDir, search, onlyActive);
        return Ok(services);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Service>> GetServiceById(int id)
    {
        var service = await _serviceCatalog.GetByIdAsync(id);
        if (service is null)
        {
            return NotFound();
        }

        return Ok(service);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<Service>> CreateService([FromBody] CreateServiceDto dto)
    {
        var service = await _serviceCatalog.CreateAsync(dto);
        return CreatedAtAction(nameof(GetServiceById), new { id = service.Id }, service);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateService(int id, [FromBody] UpdateServiceDto dto)
    {
        var updated = await _serviceCatalog.UpdateAsync(id, dto);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteService(int id)
    {
        var deleted = await _serviceCatalog.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}