using Stockify.Domain.Entities;

namespace Stockify.Domain.Interfaces;

public interface IPurchaseRepository : IRepository<Purchase>
{
    Task<Purchase?> GetPurchaseWithItemsAsync(int id);
    Task<IEnumerable<Purchase>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<string> GeneratePurchaseNumberAsync();
}
