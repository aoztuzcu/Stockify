using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Stockify.Domain.Entities;

namespace Stockify.Infrastructure.Data.Configurations;

public class GroupCodeConfiguration : IEntityTypeConfiguration<GroupCode>
{
    public void Configure(EntityTypeBuilder<GroupCode> builder)
    {
        builder.ToTable("GroupCodes");
        
        builder.HasKey(g => g.Id);
        
        builder.Property(g => g.Code)
            .IsRequired()
            .HasMaxLength(50);
        
        builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(200);
        
        builder.Property(g => g.Description)
            .HasMaxLength(500);
        
        builder.HasIndex(g => g.Code)
            .IsUnique();
        
        builder.HasMany(g => g.SubGroupCodes)
            .WithOne(s => s.GroupCode)
            .HasForeignKey(s => s.GroupCodeId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(g => g.Products)
            .WithOne(p => p.GroupCode)
            .HasForeignKey(p => p.GroupCodeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
