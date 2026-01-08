using KioscoAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KioscoAPI.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; } = null!;
        public DbSet<PrecioProducto> PreciosProducto { get; set; } = null!;
        public DbSet<Proveedor> Proveedores { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<Venta> Ventas { get; set; } = null!;
        public DbSet<VentaItem> VentasItem { get; set; } = null!;
        public DbSet<Compra> Compras { get; set; } = null!;
        public DbSet<CompraItem> ComprasItem { get; set; } =null!;
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<CajaMovimiento> CajaMovimientos { get; set; }
        public DbSet<CajaSaldo> CajaSaldos { get; set; }
        public DbSet<AppConfig> AppConfigs { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PrecioProducto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Caja>()
                .HasIndex(c => c.FechaApertura);

            modelBuilder.Entity<CajaMovimiento>()
                .HasOne(m => m.Caja)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(m => m.CajaId);

            modelBuilder.Entity<Caja>()
                .HasMany(c => c.Saldos)
                .WithOne(s => s.Caja)
                .HasForeignKey(s => s.CajaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CajaSaldo>()
                .HasIndex(s => new { s.CajaId, s.FormaPago })
                .IsUnique();
        }
    }
}
