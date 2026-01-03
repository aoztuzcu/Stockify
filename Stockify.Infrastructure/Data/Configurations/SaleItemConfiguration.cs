using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("SaleItems");
        
        builder.HasKey(si => si.Id);
        
        builder.Property(si => si.Barcode)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(si => si.ProductName)
            .IsRequired()
            .HasMaxLength(300);
        
        builder.Property(si => si.Quantity)
            .HasPrecision(18, 2);
        
        builder.Property(si => si.UnitPrice)
            .HasPrecision(18, 2);
        
        builder.Property(si => si.TotalPrice)
            .HasPrecision(18, 2);
    }
}
