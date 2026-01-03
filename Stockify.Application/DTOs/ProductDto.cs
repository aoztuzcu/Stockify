namespace Stockify.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public int GroupCodeId { get; set; }
    public string GroupCodeName { get; set; } = string.Empty;
    public int? SubGroupCodeId { get; set; }
    public string? SubGroupCodeName { get; set; }
    public string StockCode { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CurrentStock { get; set; }
    public string Unit { get; set; } = "Adet";
    public bool IsActive { get; set; }
}
