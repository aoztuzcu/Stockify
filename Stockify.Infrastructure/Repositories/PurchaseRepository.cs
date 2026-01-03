using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class PurchaseRepository : Repository<Purchase>, IPurchaseRepository
{
    public PurchaseRepository(StockifyDbContext context) : base(context)
    {
    }

    public async Task<Purchase?> GetPurchaseWithItemsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.PurchaseItems)
                .ThenInclude(pi => pi.Product)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Purchase>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Include(p => p.PurchaseItems)
            .Where(p => p.PurchaseDate >= startDate && p.PurchaseDate <= endDate)
            .OrderByDescending(p => p.PurchaseDate)
            .ToListAsync();
    }

    public async Task<string> GeneratePurchaseNumberAsync()
    {
        var year = DateTime.Now.Year;
        var lastPurchase = await _dbSet
            .Where(p => p.PurchaseNumber.StartsWith($"ALI-{year}"))
            .OrderByDescending(p => p.PurchaseNumber)
            .FirstOrDefaultAsync();

        if (lastPurchase == null)
        {
            return $"ALI-{year}-0001";
        }

        var lastNumber = int.Parse(lastPurchase.PurchaseNumber.Split('-').Last());
        return $"ALI-{year}-{(lastNumber + 1):D4}";
    }
}
