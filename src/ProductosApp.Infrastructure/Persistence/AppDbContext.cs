using Microsoft.EntityFrameworkCore;
using ProductosApp.Domain.Entities;

namespace ProductosApp.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nombre)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(p => p.Precio)
                  .HasColumnType("decimal(18,2)");

            entity.Property(p => p.FechaCreacion)
                  .HasColumnType("datetime");
        });
    }
}
