using ProductosApp.Application.DTOs;
using ProductosApp.Application.Interfaces;
using ProductosApp.Domain.Entities;
using ProductosApp.Domain.Interfaces;

namespace ProductosApp.Application.Services;

public class ProductoService : IProductoService
{
    private readonly IProductoRepository _repository;

    public ProductoService(IProductoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductoDto>> ObtenerTodosAsync()
    {
        var productos = await _repository.ObtenerTodosAsync();

        return productos.Select(p => new ProductoDto
        {
            Id            = p.Id,
            Nombre        = p.Nombre,
            Precio        = p.Precio,
            FechaCreacion = p.FechaCreacion
        });
    }

    public async Task<ProductoDto> CrearAsync(CrearProductoDto dto)
    {
        var producto = new Producto
        {
            Nombre        = dto.Nombre,
            Precio        = dto.Precio,
            FechaCreacion = dto.FechaCreacion
        };

        var creado = await _repository.AgregarAsync(producto);

        return new ProductoDto
        {
            Id            = creado.Id,
            Nombre        = creado.Nombre,
            Precio        = creado.Precio,
            FechaCreacion = creado.FechaCreacion
        };
    }
}
