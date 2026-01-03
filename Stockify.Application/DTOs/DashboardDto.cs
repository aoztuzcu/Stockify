namespace Stockify.Application.DTOs;

public class DashboardDto
{
    public int TotalProducts { get; set; }
    public int LowStockProducts { get; set; }
    public decimal TodayPurchaseAmount { get; set; }
    public decimal TodaySalesAmount { get; set; }
    public decimal TotalStockValue { get; set; }
    public List<SaleDto> RecentSales { get; set; } = new();
    public List<ProductDto> LowStockItems { get; set; } = new();
}
