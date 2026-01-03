namespace Stockify.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public int GroupCodeId { get; set; }
    public int? SubGroupCodeId { get; set; } // Optional
    public string StockCode { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CurrentStock { get; set; }
    public string Unit { get; set; } = "Adet";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? UpdatedDate { get; set; }

    // Navigation Properties
    public virtual GroupCode GroupCode { get; set; } = null!;
    public virtual SubGroupCode? SubGroupCode { get; set; }
    public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
