using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailStoreApp.Domain.Entities;

namespace RetailStoreApp.Infrastructure.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PurchaseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(p => p.PurchaseNumber)
            .IsUnique();

        builder.Property(p => p.PurchaseDate)
            .IsRequired();

        builder.Property(p => p.TotalCost)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasOne(p => p.Client)
            .WithMany(c => c.Purchases)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.PurchaseItems)
            .WithOne(pi => pi.Purchase)
            .HasForeignKey(pi => pi.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
