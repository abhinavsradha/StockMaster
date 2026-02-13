using StockMaster.API.Models;
using Microsoft.EntityFrameworkCore;

namespace StockMaster.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<VariantOption> VariantOptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ProductCode).IsUnique();
                entity.HasIndex(e => e.ProductName);
                entity.HasIndex(e => e.Active);

                entity.HasMany(e => e.Variants)
                      .WithOne(v => v.Product)
                      .HasForeignKey(v => v.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ProductVariant
            modelBuilder.Entity<ProductVariant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ProductId);

                entity.HasMany(e => e.Options)
                      .WithOne(o => o.ProductVariant)
                      .HasForeignKey(o => o.ProductVariantId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure VariantOption
            modelBuilder.Entity<VariantOption>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ProductVariantId);
            });
        }
    }
}