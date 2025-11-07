using Microsoft.EntityFrameworkCore;
using RetailStoreApp.Domain.Entities;
using RetailStoreApp.Infrastructure.Configurations;

namespace RetailStoreApp.Infrastructure.Persistence;

public class RetailStoreDbContext : DbContext
{
    public RetailStoreDbContext(DbContextOptions<RetailStoreDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply configurations
        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseItemConfiguration());
    }
}
