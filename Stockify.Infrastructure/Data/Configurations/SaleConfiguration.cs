using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");
        
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.SaleNumber)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(s => s.TotalAmount)
            .HasPrecision(18, 2);
        
        builder.Property(s => s.Discount)
            .HasPrecision(18, 2);
        
        builder.Property(s => s.NetAmount)
            .HasPrecision(18, 2);
        
        builder.HasIndex(s => s.SaleNumber)
            .IsUnique();
        
        builder.HasMany(s => s.SaleItems)
            .WithOne(si => si.Sale)
            .HasForeignKey(si => si.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
