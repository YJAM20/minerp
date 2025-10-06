using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniERP.Models;

namespace MiniERP.Data;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Product>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.RowVersion).IsRowVersion();
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
            e.Property(x => x.Cost).HasColumnType("decimal(18,2)");
        });

        b.Entity<Customer>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.RowVersion).IsRowVersion();
        });

        b.Entity<Sale>(e =>
        {
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasMany(x => x.Items).WithOne(i => i.Sale).HasForeignKey(i => i.SaleId);
        });

        b.Entity<SaleItem>(e =>
        {
            e.Property(x => x.RowVersion).IsRowVersion();
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
        });

        b.Entity<Purchase>(e =>
        {
            e.Property(x => x.RowVersion).IsRowVersion();
            e.HasMany(x => x.Items).WithOne(i => i.Purchase).HasForeignKey(i => i.PurchaseId);
        });

        b.Entity<PurchaseItem>(e =>
        {
            e.Property(x => x.RowVersion).IsRowVersion();
            e.Property(x => x.UnitCost).HasColumnType("decimal(18,2)");
        });

        b.Entity<AuditLog>(e =>
        {
            e.HasIndex(x => x.StartedAt);
        });
    }
}
