using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StockFlow.Models;
namespace StockFlow.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext(options) {
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    protected override void OnModelCreating(ModelBuilder b) {
        base.OnModelCreating(b);
        b.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        b.Entity<Product>().ToTable(t => t.HasCheckConstraint("CK_Product_Quantity", "[Quantity] >= 0"));
        b.Entity<Sale>().HasIndex(s => s.CreatedUtc);
        b.Entity<StockMovement>().HasIndex(s => new { s.ProductId, s.CreatedUtc });
        b.Entity<SaleItem>().HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<StockMovement>().HasOne(m => m.Product).WithMany().HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<SaleItem>().Ignore(i => i.LineTotal);
    }
}
