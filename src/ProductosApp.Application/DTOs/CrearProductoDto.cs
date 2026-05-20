namespace ProductosApp.Application.DTOs;

public class CrearProductoDto
{
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public DateTime FechaCreacion { get; set; }
}
