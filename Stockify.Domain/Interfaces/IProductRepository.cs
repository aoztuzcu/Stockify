using Stockify.Domain.Entities;

namespace Stockify.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByBarcodeAsync(string barcode);
    Task<Product?> GetByStockCodeAsync(string stockCode);
    Task<IEnumerable<Product>> GetByGroupCodeIdAsync(int groupCodeId);
    Task<IEnumerable<Product>> GetBySubGroupCodeIdAsync(int subGroupCodeId);
    Task<IEnumerable<Product>> GetActiveProductsAsync();
    Task<IEnumerable<Product>> GetLowStockProductsAsync(decimal threshold = 10);
    Task<Product?> GetProductWithDetailsAsync(int id);
}
