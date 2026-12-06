using Microsoft.EntityFrameworkCore;
using VentasSiul.Models.Entities;

namespace VentasSiul.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ==================== DB SETS ====================
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoComponente> ProductosComponentes { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<PagoVenta> PagosVenta { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<DetalleCompra> DetallesCompra { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<LoginAttempt> LoginAttempts { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Configuracion> Configuraciones { get; set; }
        public DbSet<Consecutivo> Consecutivos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== PRECISION DE DECIMALES ====================

            // Producto
            modelBuilder.Entity<Producto>().Property(p => p.PrecioCompra).HasPrecision(18, 2);
            modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta).HasPrecision(18, 2);
            modelBuilder.Entity<Producto>().Property(p => p.PrecioMayoreo).HasPrecision(18, 2);
            modelBuilder.Entity<Producto>().Property(p => p.FactorConversion).HasPrecision(18, 4);

            // Venta
            modelBuilder.Entity<Venta>().Property(v => v.Subtotal).HasPrecision(18, 2);
            modelBuilder.Entity<Venta>().Property(v => v.DescuentoTotal).HasPrecision(18, 2);
            modelBuilder.Entity<Venta>().Property(v => v.Total).HasPrecision(18, 2);
            modelBuilder.Entity<Venta>().Property(v => v.MontoPagado).HasPrecision(18, 2);
            modelBuilder.Entity<Venta>().Property(v => v.SaldoPendiente).HasPrecision(18, 2);

            // DetalleVenta
            modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioOriginal).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Descuento).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Subtotal).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleVenta>().Property(d => d.Cantidad).HasPrecision(18, 4);

            // PagoVenta
            modelBuilder.Entity<PagoVenta>().Property(p => p.Monto).HasPrecision(18, 2);

            // Compra
            modelBuilder.Entity<Compra>().Property(c => c.Subtotal).HasPrecision(18, 2);
            modelBuilder.Entity<Compra>().Property(c => c.Total).HasPrecision(18, 2);

            // DetalleCompra
            modelBuilder.Entity<DetalleCompra>().Property(d => d.PrecioUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleCompra>().Property(d => d.Subtotal).HasPrecision(18, 2);
            modelBuilder.Entity<DetalleCompra>().Property(d => d.Cantidad).HasPrecision(18, 4);

            // Cliente
            modelBuilder.Entity<Cliente>().Property(c => c.LimiteCredito).HasPrecision(18, 2);

            // Factura
            modelBuilder.Entity<Factura>().Property(f => f.BaseGravable).HasPrecision(18, 2);
            modelBuilder.Entity<Factura>().Property(f => f.Iva).HasPrecision(18, 2);
            modelBuilder.Entity<Factura>().Property(f => f.Total).HasPrecision(18, 2);

            // ==================== RELACIONES ====================

            // Producto -> Categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // ProductoComponente -> ProductoPadre
            modelBuilder.Entity<ProductoComponente>()
                .HasOne(pc => pc.ProductoPadre)
                .WithMany(p => p.Componentes)
                .HasForeignKey(pc => pc.ProductoPadreId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ProductoComponente>().Property(pc => pc.Cantidad).HasPrecision(18, 4);

            // ProductoComponente -> Componente
            modelBuilder.Entity<ProductoComponente>()
                .HasOne(pc => pc.Componente)
                .WithMany()
                .HasForeignKey(pc => pc.ComponenteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Venta -> Cliente
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);

            // DetalleVenta -> Venta
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            // DetalleVenta -> Producto
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // PagoVenta -> Venta
            modelBuilder.Entity<PagoVenta>()
                .HasOne(p => p.Venta)
                .WithMany(v => v.Pagos)
                .HasForeignKey(p => p.VentaId)
                .OnDelete(DeleteBehavior.Cascade);

            // PagoVenta -> Usuario
            modelBuilder.Entity<PagoVenta>()
                .HasOne(p => p.Usuario)
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            // Compra -> Proveedor
            modelBuilder.Entity<Compra>()
                .HasOne(c => c.Proveedor)
                .WithMany(p => p.Compras)
                .HasForeignKey(c => c.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            // DetalleCompra -> Compra
            modelBuilder.Entity<DetalleCompra>()
                .HasOne(d => d.Compra)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.CompraId)
                .OnDelete(DeleteBehavior.Cascade);

            // DetalleCompra -> Producto
            modelBuilder.Entity<DetalleCompra>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Factura -> Venta
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Venta)
                .WithMany(v => v.Facturas)
                .HasForeignKey(f => f.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            // AuditLog -> Usuario
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            // LoginAttempt -> Usuario
            modelBuilder.Entity<LoginAttempt>()
                .HasOne(l => l.UsuarioRelacionado)
                .WithMany()
                .HasForeignKey(l => l.UsuarioId)
                .OnDelete(DeleteBehavior.SetNull);

            // ==================== INDICES ====================

            // AuditLog
            modelBuilder.Entity<AuditLog>().HasIndex(a => a.Fecha);
            modelBuilder.Entity<AuditLog>().HasIndex(a => new { a.Entidad, a.EntidadId });
            modelBuilder.Entity<AuditLog>().HasIndex(a => a.UsuarioId);

            // LoginAttempt
            modelBuilder.Entity<LoginAttempt>().HasIndex(l => l.Fecha);
            modelBuilder.Entity<LoginAttempt>().HasIndex(l => l.Usuario);
            modelBuilder.Entity<LoginAttempt>().HasIndex(l => new { l.Usuario, l.Exitoso });

            // Venta
            modelBuilder.Entity<Venta>().HasIndex(v => v.Folio).IsUnique();
            modelBuilder.Entity<Venta>().HasIndex(v => v.Estado);
            modelBuilder.Entity<Venta>().HasIndex(v => v.ClienteId);
            modelBuilder.Entity<Venta>().HasIndex(v => v.FechaVencimiento);

            // Compra
            modelBuilder.Entity<Compra>().HasIndex(c => c.Folio).IsUnique();

            // Factura
            modelBuilder.Entity<Factura>().HasIndex(f => f.Folio).IsUnique();
            modelBuilder.Entity<Factura>().HasIndex(f => f.VentaId);

            // Producto
            modelBuilder.Entity<Producto>().HasIndex(p => p.CodigoBarras).IsUnique();
            modelBuilder.Entity<Producto>().HasIndex(p => p.CategoriaId);

            // Consecutivo
            modelBuilder.Entity<Consecutivo>()
                .HasIndex(c => new { c.TipoDocumento, c.Año, c.Mes })
                .IsUnique();

            // Configuracion
            modelBuilder.Entity<Configuracion>()
                .HasIndex(c => c.Clave)
                .IsUnique();

            // Usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // ✅ NUEVOS: INDICES UNICOS PARA NOMBRES
            modelBuilder.Entity<Categoria>()
                .HasIndex(c => c.Nombre)
                .IsUnique();

            modelBuilder.Entity<Proveedor>()
                .HasIndex(p => p.Nombre)
                .IsUnique();
        }
    }
}