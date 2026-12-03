using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Data;

public class CafeDbContext : DbContext
{
    public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
    {
    }

    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Mantenimiento> Mantenimientos => Set<Mantenimiento>();
    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.ToTable("Equipos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(80);
            entity.Property(e => e.Marca).IsRequired().HasMaxLength(60);
            entity.Property(e => e.Estado).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(e => e.FechaAdquisicion).IsRequired();
            entity.Property(e => e.ImagenUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Tecnico>(entity =>
        {
            entity.ToTable("Tecnicos");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nombre).IsRequired().HasMaxLength(80);
            entity.Property(t => t.Especialidad).IsRequired().HasMaxLength(60);
            entity.HasIndex(t => t.Nombre).IsUnique().HasDatabaseName("IX_Tecnicos_Nombre_Unico");
        });

        modelBuilder.Entity<Mantenimiento>(entity =>
        {
            entity.ToTable("Mantenimientos");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Fecha).IsRequired();
            entity.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(m => m.Descripcion).IsRequired().HasMaxLength(500);

            // Regla de negocio reforzada a nivel de base de datos:
            // un equipo no puede tener dos mantenimientos en la misma fecha.
            entity.HasIndex(m => new { m.EquipoId, m.Fecha })
                .IsUnique()
                .HasDatabaseName("IX_Mantenimientos_Equipo_Fecha_Unico");

            entity.HasOne(m => m.Equipo)
                .WithMany(e => e.Mantenimientos)
                .HasForeignKey(m => m.EquipoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Tecnico)
                .WithMany(t => t.Mantenimientos)
                .HasForeignKey(m => m.TecnicoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).IsRequired().HasMaxLength(60);
            entity.Property(c => c.Slug).IsRequired().HasMaxLength(80);
            entity.Property(c => c.Descripcion).HasMaxLength(220);
            entity.Property(c => c.Icono).IsRequired().HasMaxLength(60);
            entity.Property(c => c.Activa).HasDefaultValue(true);

            entity.HasIndex(c => c.Nombre).IsUnique().HasDatabaseName("IX_Categorias_Nombre_Unico");
            entity.HasIndex(c => c.Slug).IsUnique().HasDatabaseName("IX_Categorias_Slug_Unico");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Descripcion).IsRequired().HasMaxLength(600);
            entity.Property(p => p.PrecioCop).HasPrecision(12, 0).IsRequired();
            entity.Property(p => p.Stock).IsRequired();
            entity.Property(p => p.Disponible).HasDefaultValue(true);
            entity.Property(p => p.Destacado).HasDefaultValue(false);
            entity.Property(p => p.ImagenUrl).HasMaxLength(500);
            entity.Property(p => p.FechaCreacion).IsRequired();

            entity.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Codigo).IsRequired().HasMaxLength(24);
            entity.Property(p => p.NombreCliente).IsRequired().HasMaxLength(80);
            entity.Property(p => p.MesaODireccion).IsRequired().HasMaxLength(120);
            entity.Property(p => p.MetodoPago).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(p => p.Notas).HasMaxLength(300);
            entity.Property(p => p.Estado).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(p => p.TotalCop).HasPrecision(12, 0).IsRequired();
            entity.Property(p => p.FechaCreacion).IsRequired();

            entity.HasIndex(p => p.Codigo).IsUnique().HasDatabaseName("IX_Pedidos_Codigo_Unico");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.ToTable("DetallesPedido");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.NombreProducto).IsRequired().HasMaxLength(100);
            entity.Property(d => d.PrecioUnitarioCop).HasPrecision(12, 0).IsRequired();
            entity.Property(d => d.Cantidad).IsRequired();

            entity.HasOne(d => d.Pedido)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Producto)
                .WithMany(p => p.DetallesPedido)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
