using CafeC.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeC.Data;

public class CafeDbContext : DbContext
{
    public CafeDbContext(DbContextOptions<CafeDbContext> options) : base(options)
    {
    }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<TokenAcceso> TokensAcceso => Set<TokenAcceso>();
    public DbSet<StockMarcaCafe> StockMarcasCafe => Set<StockMarcaCafe>();
    public DbSet<GastoMensual> GastosMensuales => Set<GastoMensual>();
    public DbSet<Repartidor> Repartidores => Set<Repartidor>();
    public DbSet<OrdenCliente> OrdenesCliente => Set<OrdenCliente>();
    public DbSet<DetalleOrdenCliente> DetallesOrdenCliente => Set<DetalleOrdenCliente>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
    public DbSet<NotificacionPedido> NotificacionesPedido => Set<NotificacionPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var esSqlite = Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite";

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nombre).IsRequired().HasMaxLength(60);
            entity.Property(c => c.Slug).IsRequired().HasMaxLength(80);
            entity.Property(c => c.Seccion).IsRequired().HasMaxLength(20);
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
            entity.Property(p => p.Seccion).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Subtipo).IsRequired().HasMaxLength(20);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Descripcion).IsRequired().HasMaxLength(600);
            entity.Property(p => p.SaboresDisponibles).HasMaxLength(300);
            var precioProp = entity.Property(p => p.PrecioCop).IsRequired();
            if (esSqlite) precioProp.HasConversion<double>();
            entity.Property(p => p.Stock).IsRequired();
            entity.Property(p => p.Disponible).HasDefaultValue(true);
            entity.Property(p => p.Destacado).HasDefaultValue(false);
            entity.Property(p => p.EsComboEspecial).HasDefaultValue(false);
            entity.Property(p => p.ImagenUrl).HasMaxLength(500);
            entity.Property(p => p.FechaCreacion).IsRequired();

            entity.HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.NombreCompleto).IsRequired().HasMaxLength(100);
            entity.Property(u => u.NombreUsuario).HasColumnName("Usuario").IsRequired().HasMaxLength(80);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(120);
            entity.Property(u => u.Contrasena).IsRequired().HasMaxLength(260);
            entity.Property(u => u.Rol).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(u => u.Activo).HasDefaultValue(true);
            entity.Property(u => u.FechaRegistro).IsRequired();

            entity.HasIndex(u => u.NombreUsuario).IsUnique().HasDatabaseName("IX_Usuarios_Usuario_Unico");
            entity.HasIndex(u => u.Email).IsUnique().HasDatabaseName("IX_Usuarios_Email_Unico");
        });

        modelBuilder.Entity<TokenAcceso>(entity =>
        {
            entity.ToTable("TokensAcceso");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Token).IsRequired().HasMaxLength(120);
            entity.Property(t => t.Rol).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(t => t.TipoCredencial).IsRequired().HasMaxLength(40);
            entity.Property(t => t.PermisosAsignados).IsRequired().HasMaxLength(240);
            entity.Property(t => t.ClaveFirma).HasMaxLength(120);
            entity.Property(t => t.Descripcion).HasMaxLength(200);
            entity.Property(t => t.Activo).HasDefaultValue(true);
            entity.Property(t => t.FechaCreacion).IsRequired();

            entity.HasIndex(t => t.Token).IsUnique().HasDatabaseName("IX_TokensAcceso_Token_Unico");

            entity.HasOne(t => t.Usuario)
                .WithMany(u => u.Tokens)
                .HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StockMarcaCafe>(entity =>
        {
            entity.ToTable("StockMarcasCafe");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Marca).IsRequired().HasMaxLength(80);
            entity.Property(s => s.Origen).IsRequired().HasMaxLength(60);
            entity.Property(s => s.TipoTostion).IsRequired().HasMaxLength(30);
            var kilosProp = entity.Property(s => s.StockKilos).IsRequired();
            var costoProp = entity.Property(s => s.CostoKiloCop).IsRequired();
            if (esSqlite)
            {
                kilosProp.HasConversion<double>();
                costoProp.HasConversion<double>();
            }
            entity.Property(s => s.BolsasDisponibles).IsRequired();
            entity.Property(s => s.Disponible).HasDefaultValue(true);
            entity.Property(s => s.UltimaReposicion).IsRequired();

            entity.HasIndex(s => s.Marca).IsUnique().HasDatabaseName("IX_StockMarcasCafe_Marca_Unico");
        });

        modelBuilder.Entity<GastoMensual>(entity =>
        {
            entity.ToTable("GastosMensuales");
            entity.HasKey(g => g.Id);
            entity.Property(g => g.Anio).IsRequired();
            entity.Property(g => g.Mes).IsRequired();
            entity.Property(g => g.Concepto).IsRequired().HasMaxLength(140);
            entity.Property(g => g.CategoriaGasto).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(g => g.Proveedor).HasMaxLength(100);
            var montoProp = entity.Property(g => g.MontoCop).IsRequired();
            if (esSqlite) montoProp.HasConversion<double>();
            entity.Property(g => g.Pagado).HasDefaultValue(true);
            entity.Property(g => g.FechaGasto).IsRequired().HasMaxLength(20);
            entity.Property(g => g.Observaciones).HasMaxLength(240);
        });

        modelBuilder.Entity<Repartidor>(entity =>
        {
            entity.ToTable("Repartidores");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Codigo).IsRequired().HasMaxLength(16);
            entity.Property(r => r.Nombre).IsRequired().HasMaxLength(80);
            entity.Property(r => r.Telefono).IsRequired().HasMaxLength(25);
            entity.Property(r => r.Vehiculo).IsRequired().HasMaxLength(80);
            entity.Property(r => r.Disponible).HasDefaultValue(true);

            entity.HasIndex(r => r.Codigo).IsUnique().HasDatabaseName("IX_Repartidores_Codigo_Unico");
        });

        modelBuilder.Entity<OrdenCliente>(entity =>
        {
            entity.ToTable("OrdenesCliente");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.ClaveSesion).IsRequired().HasMaxLength(80);
            entity.Property(o => o.EstadoOrden).IsRequired().HasMaxLength(20);

            var subPan = entity.Property(o => o.SubtotalPanaderiaCop).IsRequired();
            var subBeb = entity.Property(o => o.SubtotalBebidasCop).IsRequired();
            var subGra = entity.Property(o => o.SubtotalCafeGranoCop).IsRequired();
            var imp = entity.Property(o => o.ImpuestoCop).IsRequired();
            var tot = entity.Property(o => o.TotalCop).IsRequired();
            if (esSqlite)
            {
                subPan.HasConversion<double>();
                subBeb.HasConversion<double>();
                subGra.HasConversion<double>();
                imp.HasConversion<double>();
                tot.HasConversion<double>();
            }

            entity.HasOne(o => o.Usuario)
                .WithMany(u => u.OrdenesCliente)
                .HasForeignKey(o => o.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<DetalleOrdenCliente>(entity =>
        {
            entity.ToTable("DetallesOrdenCliente");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Seccion).IsRequired().HasMaxLength(20);
            entity.Property(d => d.NombreProducto).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Configuracion).HasMaxLength(240);
            entity.Property(d => d.ComentarioItem).HasMaxLength(120);
            var unitProp = entity.Property(d => d.PrecioUnitarioCop).IsRequired();
            if (esSqlite) unitProp.HasConversion<double>();
            entity.Property(d => d.Cantidad).IsRequired();

            entity.HasOne(d => d.OrdenCliente)
                .WithMany(o => o.Detalles)
                .HasForeignKey(d => d.OrdenClienteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.ToTable("Pedidos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.OrdenClienteId).IsRequired();
            entity.Property(p => p.NumeroLlegada).IsRequired();
            entity.Property(p => p.Codigo).IsRequired().HasMaxLength(24);
            entity.Property(p => p.NombreCliente).IsRequired().HasMaxLength(80);
            entity.Property(p => p.TelefonoContacto).HasMaxLength(25);
            entity.Property(p => p.ModalidadEntrega).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(p => p.MesaODireccion).IsRequired().HasMaxLength(120);
            entity.Property(p => p.MetodoPago).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(p => p.EstadoPago).IsRequired().HasMaxLength(30);
            entity.Property(p => p.PagoConfirmado).HasDefaultValue(false);
            entity.Property(p => p.PeticionEspecial).HasMaxLength(120);
            entity.Property(p => p.Estado).HasConversion<string>().HasMaxLength(30).IsRequired();

            var subPan = entity.Property(p => p.SubtotalPanaderiaCop).IsRequired();
            var subBeb = entity.Property(p => p.SubtotalBebidasCop).IsRequired();
            var subGra = entity.Property(p => p.SubtotalCafeGranoCop).IsRequired();
            var impProp = entity.Property(p => p.ImpuestoCop).IsRequired();
            var totalProp = entity.Property(p => p.TotalCop).IsRequired();

            if (esSqlite)
            {
                subPan.HasConversion<double>();
                subBeb.HasConversion<double>();
                subGra.HasConversion<double>();
                impProp.HasConversion<double>();
                totalProp.HasConversion<double>();
            }

            entity.Property(p => p.ComprobanteGeneradoRuta).HasMaxLength(260);
            entity.Property(p => p.ComprobanteAnexadoRuta).HasMaxLength(260);
            entity.Property(p => p.FechaCreacion).IsRequired();

            entity.HasIndex(p => p.OrdenClienteId).IsUnique().HasDatabaseName("IX_Pedidos_OrdenClienteId_Unico");
            entity.HasIndex(p => p.Codigo).IsUnique().HasDatabaseName("IX_Pedidos_Codigo_Unico");
            entity.HasIndex(p => p.NumeroLlegada).IsUnique().HasDatabaseName("IX_Pedidos_NumeroLlegada_Unico");

            entity.HasOne(p => p.OrdenCliente)
                .WithOne(o => o.PedidoGenerado)
                .HasForeignKey<Pedido>(p => p.OrdenClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(p => p.Repartidor)
                .WithMany(r => r.Pedidos)
                .HasForeignKey(p => p.RepartidorId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.ToTable("DetallesPedido");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Seccion).IsRequired().HasMaxLength(20);
            entity.Property(d => d.NombreProducto).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Configuracion).HasMaxLength(240);
            entity.Property(d => d.ComentarioItem).HasMaxLength(120);
            var unitarioProp = entity.Property(d => d.PrecioUnitarioCop).IsRequired();
            if (esSqlite) unitarioProp.HasConversion<double>();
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

        modelBuilder.Entity<NotificacionPedido>(entity =>
        {
            entity.ToTable("NotificacionesPedido");
            entity.HasKey(n => n.Id);
            entity.Property(n => n.CodigoPedido).IsRequired().HasMaxLength(24);
            entity.Property(n => n.Etapa).IsRequired().HasMaxLength(20);
            entity.Property(n => n.Titulo).IsRequired().HasMaxLength(120);
            entity.Property(n => n.Mensaje).IsRequired().HasMaxLength(300);
            entity.Property(n => n.Leida).HasDefaultValue(false);
            entity.Property(n => n.FechaCreacion).IsRequired();

            entity.HasOne(n => n.Pedido)
                .WithMany(p => p.Notificaciones)
                .HasForeignKey(n => n.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(n => n.Usuario)
                .WithMany(u => u.Notificaciones)
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
