using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class SaleRepository : Repository<Sale>, ISaleRepository
{
    public SaleRepository(StockifyDbContext context) : base(context)
    {
    }

    public async Task<Sale?> GetSaleWithItemsAsync(int id)
    {
        return await _dbSet
            .Include(s => s.SaleItems)
                .ThenInclude(si => si.Product)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Include(s => s.SaleItems)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<string> GenerateSaleNumberAsync()
    {
        var year = DateTime.Now.Year;
        var lastSale = await _dbSet
            .Where(s => s.SaleNumber.StartsWith($"SAT-{year}"))
            .OrderByDescending(s => s.SaleNumber)
            .FirstOrDefaultAsync();

        if (lastSale == null)
        {
            return $"SAT-{year}-0001";
        }

        var lastNumber = int.Parse(lastSale.SaleNumber.Split('-').Last());
        return $"SAT-{year}-{(lastNumber + 1):D4}";
    }

    public async Task<IEnumerable<Sale>> GetRecentSalesAsync(int count = 10)
    {
        return await _dbSet
            .Include(s => s.SaleItems)
            .OrderByDescending(s => s.SaleDate)
            .Take(count)
            .ToListAsync();
    }
}
