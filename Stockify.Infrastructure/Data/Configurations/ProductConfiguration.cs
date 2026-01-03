using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.StockCode)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(p => p.Barcode)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(300);
        
        builder.Property(p => p.Description)
            .HasMaxLength(1000);
        
        builder.Property(p => p.PurchasePrice)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.SalePrice)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.CurrentStock)
            .HasPrecision(18, 2);
        
        builder.Property(p => p.Unit)
            .IsRequired()
            .HasMaxLength(20);
        
        builder.HasIndex(p => p.StockCode)
            .IsUnique();
        
        builder.HasIndex(p => p.Barcode)
            .IsUnique();
        
        builder.HasMany(p => p.PurchaseItems)
            .WithOne(pi => pi.Product)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(p => p.SaleItems)
            .WithOne(si => si.Product)
            .HasForeignKey(si => si.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
