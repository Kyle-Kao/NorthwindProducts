using Microsoft.EntityFrameworkCore;
using NorthwindProducts.Api.Models;

namespace NorthwindProducts.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(15);
            entity.Property(c => c.Description).HasMaxLength(200);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);
            entity.Property(p => p.ProductName).IsRequired().HasMaxLength(40);
            entity.Property(p => p.QuantityPerUnit).HasMaxLength(20);

            // 價格：總共 18 位數，其中 2 位小數
            entity.Property(p => p.UnitPrice).HasPrecision(18, 2);

            // 一對多；分類底下還有商品時，不允許刪除分類
            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData.Seed(modelBuilder);
    }
}