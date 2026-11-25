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
    }
}
