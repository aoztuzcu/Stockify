using Stockify.Application.DTOs;

namespace Stockify.Application.Services;

public interface IReportService
{
    Task<IEnumerable<SalesReportDto>> GetSalesByGroupCodeAsync(DateTime startDate, DateTime endDate, int? groupCodeId = null, int? subGroupCodeId = null);
    Task<Dictionary<string, decimal>> GetSalesSummaryAsync(DateTime startDate, DateTime endDate);
}
