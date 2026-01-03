using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class SubGroupCodeConfiguration : IEntityTypeConfiguration<SubGroupCode>
{
    public void Configure(EntityTypeBuilder<SubGroupCode> builder)
    {
        builder.ToTable("SubGroupCodes");
        
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Code)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(s => s.Description)
            .HasMaxLength(500);
        
        builder.HasIndex(s => s.Code)
            .IsUnique();
        
        builder.HasMany(s => s.Products)
            .WithOne(p => p.SubGroupCode)
            .HasForeignKey(p => p.SubGroupCodeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
