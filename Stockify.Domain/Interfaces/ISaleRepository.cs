using Stockify.Domain.Entities;

namespace Stockify.Domain.Interfaces;

public interface ISaleRepository : IRepository<Sale>
{
    Task<Sale?> GetSaleWithItemsAsync(int id);
    Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<string> GenerateSaleNumberAsync();
    Task<IEnumerable<Sale>> GetRecentSalesAsync(int count = 10);
}
