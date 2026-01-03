using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(StockifyDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetByBarcodeAsync(string barcode)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .FirstOrDefaultAsync(p => p.Barcode == barcode && p.IsActive);
    }

    public async Task<Product?> GetByStockCodeAsync(string stockCode)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .FirstOrDefaultAsync(p => p.StockCode == stockCode && p.IsActive);
    }

    public async Task<IEnumerable<Product>> GetByGroupCodeIdAsync(int groupCodeId)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .Where(p => p.GroupCodeId == groupCodeId && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetBySubGroupCodeIdAsync(int subGroupCodeId)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .Where(p => p.SubGroupCodeId == subGroupCodeId && p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync()
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync(decimal threshold = 10)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .Where(p => p.IsActive && p.CurrentStock <= threshold)
            .OrderBy(p => p.CurrentStock)
            .ToListAsync();
    }

    public async Task<Product?> GetProductWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(p => p.GroupCode)
            .Include(p => p.SubGroupCode)
            .Include(p => p.PurchaseItems)
                .ThenInclude(pi => pi.Purchase)
            .Include(p => p.SaleItems)
                .ThenInclude(si => si.Sale)
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
