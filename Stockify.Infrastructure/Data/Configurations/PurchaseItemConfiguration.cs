using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class PurchaseItemConfiguration : IEntityTypeConfiguration<PurchaseItem>
{
    public void Configure(EntityTypeBuilder<PurchaseItem> builder)
    {
        builder.ToTable("PurchaseItems");
        
        builder.HasKey(pi => pi.Id);
        
        builder.Property(pi => pi.Quantity)
            .HasPrecision(18, 2);
        
        builder.Property(pi => pi.UnitPrice)
            .HasPrecision(18, 2);
        
        builder.Property(pi => pi.TotalPrice)
            .HasPrecision(18, 2);
    }
}
