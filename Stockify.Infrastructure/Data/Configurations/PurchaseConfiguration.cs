using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("Purchases");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.PurchaseNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(p => p.SupplierName)
            .HasMaxLength(200);
        
        builder.Property(p => p.TotalAmount)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.Description)
            .HasMaxLength(500);
        
        builder.HasIndex(p => p.PurchaseNumber)
            .IsUnique();
        
        builder.HasMany(p => p.PurchaseItems)
            .WithOne(pi => pi.Purchase)
            .HasForeignKey(pi => pi.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
