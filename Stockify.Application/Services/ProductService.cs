using Stockify.Application.DTOs;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto?> GetProductByBarcodeAsync(string barcode);
    Task<ProductDto?> GetProductByStockCodeAsync(string stockCode);
    Task<IEnumerable<ProductDto>> GetProductsByGroupIdAsync(int groupId);
    Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(decimal threshold = 10);
    Task<int> CreateProductAsync(ProductDto dto);
    Task UpdateProductAsync(ProductDto dto);
    Task DeleteProductAsync(int id);
}

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<ProductDto?> GetProductByBarcodeAsync(string barcode)
    {
        var product = await _unitOfWork.Products.GetByBarcodeAsync(barcode);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<ProductDto?> GetProductByStockCodeAsync(string stockCode)
    {
        var product = await _unitOfWork.Products.GetByStockCodeAsync(stockCode);
        return product != null ? MapToDto(product) : null;
    }

    public async Task<IEnumerable<ProductDto>> GetProductsByGroupIdAsync(int groupId)
    {
        var products = await _unitOfWork.Products.GetByGroupCodeIdAsync(groupId);
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(decimal threshold = 10)
    {
        var products = await _unitOfWork.Products.GetLowStockProductsAsync(threshold);
        return products.Select(MapToDto);
    }

    public async Task<int> CreateProductAsync(ProductDto dto)
    {
        var product = new Product
        {
            GroupCodeId = dto.GroupCodeId,
            SubGroupCodeId = dto.SubGroupCodeId,
            StockCode = dto.StockCode,
            Barcode = dto.Barcode,
            Name = dto.Name,
            Description = dto.Description,
            PurchasePrice = dto.PurchasePrice,
            SalePrice = dto.SalePrice,
            CurrentStock = dto.CurrentStock,
            Unit = dto.Unit,
            IsActive = dto.IsActive
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.CompleteAsync();
        return product.Id;
    }

    public async Task UpdateProductAsync(ProductDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.Id);
        if (product == null) throw new Exception("Product not found");

        product.GroupCodeId = dto.GroupCodeId;
        product.SubGroupCodeId = dto.SubGroupCodeId;
        product.StockCode = dto.StockCode;
        product.Barcode = dto.Barcode;
        product.Name = dto.Name;
        product.Description = dto.Description;
        product.PurchasePrice = dto.PurchasePrice;
        product.SalePrice = dto.SalePrice;
        product.Unit = dto.Unit;
        product.IsActive = dto.IsActive;
        product.UpdatedDate = DateTime.Now;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) throw new Exception("Product not found");

        product.IsActive = false;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.CompleteAsync();
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            GroupCodeId = product.GroupCodeId,
            GroupCodeName = product.GroupCode?.Name ?? "",
            SubGroupCodeId = product.SubGroupCodeId,
            SubGroupCodeName = product.SubGroupCode?.Name,
            StockCode = product.StockCode,
            Barcode = product.Barcode,
            Name = product.Name,
            Description = product.Description,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            CurrentStock = product.CurrentStock,
            Unit = product.Unit,
            IsActive = product.IsActive
        };
    }
}
