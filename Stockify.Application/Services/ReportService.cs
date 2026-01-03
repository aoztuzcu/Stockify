using Stockify.Application.DTOs;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SalesReportDto>> GetSalesByGroupCodeAsync(
        DateTime startDate, 
        DateTime endDate, 
        int? groupCodeId = null, 
        int? subGroupCodeId = null)
    {
        var sales = await _unitOfWork.Sales.GetSalesByDateRangeAsync(startDate, endDate);
        
        var saleItems = sales.SelectMany(s => s.SaleItems).ToList();
        
        // Get all products with their group information
        var productIds = saleItems.Select(si => si.ProductId).Distinct().ToList();
        var products = await _unitOfWork.Products.GetAllAsync();
        var productsDict = products.Where(p => productIds.Contains(p.Id))
                                   .ToDictionary(p => p.Id);

        // Filter by group code if specified
        if (groupCodeId.HasValue)
        {
            productsDict = productsDict.Where(p => p.Value.GroupCodeId == groupCodeId.Value)
                                      .ToDictionary(p => p.Key, p => p.Value);
        }

        // Filter by sub-group code if specified
        if (subGroupCodeId.HasValue)
        {
            productsDict = productsDict.Where(p => p.Value.SubGroupCodeId == subGroupCodeId.Value)
                                      .ToDictionary(p => p.Key, p => p.Value);
        }

        // Join sale items with products and group by group code / sub-group code
        var reportData = saleItems
            .Where(si => productsDict.ContainsKey(si.ProductId))
            .Select(si => new
            {
                SaleItem = si,
                Product = productsDict[si.ProductId]
            })
            .GroupBy(x => new
            {
                GroupCodeId = x.Product.GroupCodeId,
                SubGroupCodeId = x.Product.SubGroupCodeId
            })
            .Select(g => new
            {
                GroupCodeId = g.Key.GroupCodeId,
                SubGroupCodeId = g.Key.SubGroupCodeId,
                Items = g.ToList()
            })
            .ToList();

        // Get group codes and sub-group codes for display names
        var groupCodes = await _unitOfWork.GroupCodes.GetAllAsync();
        var subGroupCodes = await _unitOfWork.SubGroupCodes.GetAllAsync();
        
        var groupCodesDict = groupCodes.ToDictionary(gc => gc.Id);
        var subGroupCodesDict = subGroupCodes.ToDictionary(sgc => sgc.Id);

        var reports = reportData.Select(data =>
        {
            var groupCode = groupCodesDict.GetValueOrDefault(data.GroupCodeId);
            var subGroupCode = data.SubGroupCodeId.HasValue 
                ? subGroupCodesDict.GetValueOrDefault(data.SubGroupCodeId.Value) 
                : null;

            var totalSales = data.Items.Sum(i => i.SaleItem.TotalPrice);
            var totalCost = data.Items.Sum(i => i.SaleItem.Quantity * i.Product.PurchasePrice);
            var profit = totalSales - totalCost;

            return new SalesReportDto
            {
                GroupCode = groupCode?.Code ?? "Bilinmeyen",
                GroupName = groupCode?.Name ?? "Bilinmeyen",
                SubGroupCode = subGroupCode?.Code,
                SubGroupName = subGroupCode?.Name,
                ProductCount = data.Items.Select(i => i.Product.Id).Distinct().Count(),
                TotalQuantity = data.Items.Sum(i => i.SaleItem.Quantity),
                TotalSales = totalSales,
                TotalCost = totalCost,
                Profit = profit,
                ProfitMargin = totalSales > 0 ? (profit / totalSales) * 100 : 0
            };
        }).OrderByDescending(r => r.TotalSales).ToList();

        return reports;
    }

    public async Task<Dictionary<string, decimal>> GetSalesSummaryAsync(DateTime startDate, DateTime endDate)
    {
        var sales = await _unitOfWork.Sales.GetSalesByDateRangeAsync(startDate, endDate);
        
        var totalSales = sales.Sum(s => s.NetAmount);
        var totalDiscount = sales.Sum(s => s.Discount);
        var salesCount = sales.Count();
        var averageSale = salesCount > 0 ? totalSales / salesCount : 0;

        return new Dictionary<string, decimal>
        {
            { "TotalSales", totalSales },
            { "TotalDiscount", totalDiscount },
            { "SalesCount", salesCount },
            { "AverageSale", averageSale }
        };
    }
}
