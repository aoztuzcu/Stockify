using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Infrastructure.Data.Configurations;

namespace Stockify.Infrastructure.Data;

public class StockifyDbContext : DbContext
{
    public StockifyDbContext(DbContextOptions<StockifyDbContext> options) : base(options)
    {
    }

    public DbSet<GroupCode> GroupCodes { get; set; }
    public DbSet<SubGroupCode> SubGroupCodes { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseItem> PurchaseItems { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new GroupCodeConfiguration());
        modelBuilder.ApplyConfiguration(new SubGroupCodeConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseItemConfiguration());
        modelBuilder.ApplyConfiguration(new SaleConfiguration());
        modelBuilder.ApplyConfiguration(new SaleItemConfiguration());

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed GroupCodes
        modelBuilder.Entity<GroupCode>().HasData(
            new GroupCode { Id = 1, Code = "BEYAZ_ESYA", Name = "Beyaz Eşya", Description = "Ev aletleri ve beyaz eşya ürünleri", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
            new GroupCode { Id = 2, Code = "ELEKTRONIK", Name = "Elektronik", Description = "Elektronik cihazlar", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
            new GroupCode { Id = 3, Code = "MOBILYA", Name = "Mobilya", Description = "Ev ve ofis mobilyaları", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) }
        );

        // Seed SubGroupCodes
        modelBuilder.Entity<SubGroupCode>().HasData(
            new SubGroupCode { Id = 1, GroupCodeId = 1, Code = "BUZDOLABI", Name = "Buzdolabı", Description = "Buzdolabı ve derin dondurucu", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
            new SubGroupCode { Id = 2, GroupCodeId = 1, Code = "CAMASIR_MAK", Name = "Çamaşır Makinesi", Description = "Çamaşır ve kurutma makineleri", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
            new SubGroupCode { Id = 3, GroupCodeId = 2, Code = "BILGISAYAR", Name = "Bilgisayar", Description = "Masaüstü ve dizüstü bilgisayarlar", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
            new SubGroupCode { Id = 4, GroupCodeId = 2, Code = "TELEFON", Name = "Telefon", Description = "Akıllı telefonlar", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) }
        );
    }
}
