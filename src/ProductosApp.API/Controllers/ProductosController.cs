using Microsoft.AspNetCore.Mvc;
using ProductosApp.Application.DTOs;
using ProductosApp.Application.Interfaces;

namespace ProductosApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _service;

    public ProductosController(IProductoService service)
    {
        _service = service;
    }

    /// <summary>
    /// GET /api/productos — devuelve todos los productos.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var productos = await _service.ObtenerTodosAsync();
        return Ok(productos);
    }

    /// <summary>
    /// POST /api/productos — crea un nuevo producto.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearProductoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var creado = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerTodos), new { id = creado.Id }, creado);
    }
}
