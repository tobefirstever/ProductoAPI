using Microsoft.EntityFrameworkCore;
using ProductosApp.Domain.Entities;
using ProductosApp.Domain.Interfaces;
using ProductosApp.Infrastructure.Persistence;

namespace ProductosApp.Infrastructure.Repositories;

public class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Producto>> ObtenerTodosAsync()
    {
        return await _context.Productos
                             .OrderByDescending(p => p.FechaCreacion)
                             .ToListAsync();
    }

    public async Task<Producto> AgregarAsync(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }
}
