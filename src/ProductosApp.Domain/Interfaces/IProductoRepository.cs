using ProductosApp.Domain.Entities;

namespace ProductosApp.Domain.Interfaces;

public interface IProductoRepository
{
    Task<IEnumerable<Producto>> ObtenerTodosAsync();
    Task<Producto> AgregarAsync(Producto producto);
}
