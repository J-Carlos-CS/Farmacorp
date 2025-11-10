using FarmaCorp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FarmaCorp.Infrastructure.Data
{
    public class FarmacorpDbContext : DbContext
    {
        public FarmacorpDbContext(DbContextOptions<FarmacorpDbContext> options) : base(options) { }
        public DbSet<ExpProducto> ExpProductos => Set<ExpProducto>();
        public DbSet<ProductoERP> Productos => Set<ProductoERP>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<ProductosCategorias> ProductosCategorias => Set<ProductosCategorias>();
        public DbSet<CodigoBarra> CodigosBarras => Set<CodigoBarra>();
        public DbSet<VentaExpress> VentaExpress => Set<VentaExpress>();
        public DbSet<TiposProducto> TiposProducto => Set<TiposProducto>();
        public DbSet<BusinessStrategy> BusinessStrategy => Set<BusinessStrategy>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Farmacorp");
            modelBuilder.Entity<ExpProducto>(eb =>
            {
                eb.HasKey(e => e.IdProducto);
                eb.Property(e => e.Nombre).HasMaxLength(250).IsRequired();
                eb.Property(e => e.Precio).HasColumnType("decimal(18,4)");
                eb.HasOne(e => e.TipoProducto).WithMany(t => t.ExpProductos).HasForeignKey(e => e.IdTipoProducto);
            });

            modelBuilder.Entity<ProductoERP>(eb =>
            {
                eb.HasKey(e => e.IdProducto);
                eb.Property(e => e.Costo).HasColumnType("decimal(18,4)").IsRequired();
                eb.Property(e => e.UniqueCodigo).HasMaxLength(100).IsRequired();
                eb.HasIndex(e => e.UniqueCodigo).IsUnique();
                eb.HasOne(e => e.ExpProducto).WithOne(p => p.ProductoERP).HasForeignKey<ProductoERP>(p => p.IdProducto);
            });

            modelBuilder.Entity<Categoria>(eb =>
            {
                eb.HasKey(e => e.IdCategoria);
                eb.Property(e => e.Descripcion).HasMaxLength(200).IsRequired();
                eb.HasOne(e => e.CategoriaPadre).WithMany().HasForeignKey(e => e.IdCategoriaPadre);
            });

            modelBuilder.Entity<ProductosCategorias>(eb =>
            {
                eb.HasKey(e => e.IdDetalle);
                eb.HasIndex(e => new { e.IdProducto, e.IdCategoria }).IsUnique();
                eb.HasOne(pc => pc.Producto).WithMany(p => p.ProductosCategorias).HasForeignKey(pc => pc.IdProducto);
                eb.HasOne(pc => pc.Categoria).WithMany(c => c.ProductosCategorias).HasForeignKey(pc => pc.IdCategoria);
            });

            modelBuilder.Entity<CodigoBarra>(eb =>
            {
                eb.HasKey(e => e.IdCodigoBarra);
                eb.Property(e => e.UniqueCodigo).HasMaxLength(100).IsRequired();
                eb.HasIndex(e => e.UniqueCodigo).IsUnique();
                eb.HasOne(cb => cb.Producto).WithMany(p => p.CodigosBarras).HasForeignKey(cb => cb.IdProducto);
            });

            modelBuilder.Entity<VentaExpress>(eb =>
            {
                eb.HasKey(e => e.Id);
                eb.Property(e => e.Precio).HasColumnType("decimal(18,4)");
                eb.Property(e => e.Descuento).HasColumnType("decimal(18,4)");
                eb.Property(e => e.Total).HasColumnType("decimal(18,4)");
                eb.HasOne<VentaExpress>().WithMany().HasForeignKey(v => v.IdProducto).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TiposProducto>(eb =>
            {
                eb.HasKey(e => e.IdTipoProducto);
                eb.Property(e => e.Descripcion).HasMaxLength(200).IsRequired();
            });

            modelBuilder.Entity<BusinessStrategy>(eb =>
            {
                eb.HasKey(e => e.IdStrategy);
                eb.Property(e => e.Name).HasMaxLength(100).IsRequired();
                eb.Property(e => e.MarginPercent).HasColumnType("decimal(5,2)");
                eb.Property(e => e.SaleDiscountPercent).HasColumnType("decimal(5,2)");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
