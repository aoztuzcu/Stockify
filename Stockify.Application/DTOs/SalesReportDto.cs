using Stockify.Domain.Entities;

namespace Stockify.Application.DTOs;

public class SalesReportDto
{
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string? SubGroupCode { get; set; }
    public string? SubGroupName { get; set; }
    public int ProductCount { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalCost { get; set; }
    public decimal Profit { get; set; }
    public decimal ProfitMargin { get; set; }
}

public class SalesReportFilterDto
{
    public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-1);
    public DateTime EndDate { get; set; } = DateTime.Now;
    public int? GroupCodeId { get; set; }
    public int? SubGroupCodeId { get; set; }
}
