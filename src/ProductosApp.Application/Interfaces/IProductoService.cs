using ProductosApp.Application.DTOs;

namespace ProductosApp.Application.Interfaces;

public interface IProductoService
{
    Task<IEnumerable<ProductoDto>> ObtenerTodosAsync();
    Task<ProductoDto> CrearAsync(CrearProductoDto dto);
}
