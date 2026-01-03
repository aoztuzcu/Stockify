using Stockify.Application.DTOs;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public interface ISaleService
{
    Task<IEnumerable<SaleDto>> GetAllSalesAsync();
    Task<SaleDto?> GetSaleByIdAsync(int id);
    Task<IEnumerable<SaleDto>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<SaleDto>> GetRecentSalesAsync(int count = 10);
    Task<int> CreateSaleAsync(SaleDto dto);
    Task UpdateSaleAsync(SaleDto dto);
    Task DeleteSaleAsync(int id);
}

public class SaleService : ISaleService
{
    private readonly IUnitOfWork _unitOfWork;

    public SaleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<SaleDto>> GetAllSalesAsync()
    {
        var sales = await _unitOfWork.Sales.GetAllAsync();
        return sales.Select(MapToDto);
    }

    public async Task<SaleDto?> GetSaleByIdAsync(int id)
    {
        var sale = await _unitOfWork.Sales.GetSaleWithItemsAsync(id);
        return sale != null ? MapToDto(sale) : null;
    }

    public async Task<IEnumerable<SaleDto>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var sales = await _unitOfWork.Sales.GetSalesByDateRangeAsync(startDate, endDate);
        return sales.Select(MapToDto);
    }

    public async Task<IEnumerable<SaleDto>> GetRecentSalesAsync(int count = 10)
    {
        var sales = await _unitOfWork.Sales.GetRecentSalesAsync(count);
        return sales.Select(MapToDto);
    }

    public async Task<int> CreateSaleAsync(SaleDto dto)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var saleNumber = await _unitOfWork.Sales.GenerateSaleNumberAsync();
            
            var sale = new Sale
            {
                SaleNumber = saleNumber,
                SaleDate = dto.SaleDate,
                TotalAmount = dto.Items.Sum(i => i.TotalPrice),
                Discount = dto.Discount,
                NetAmount = dto.Items.Sum(i => i.TotalPrice) - dto.Discount
            };

            await _unitOfWork.Sales.AddAsync(sale);
            await _unitOfWork.CompleteAsync();

            foreach (var itemDto in dto.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {itemDto.ProductId} not found");

                // Check stock availability
                if (product.CurrentStock < itemDto.Quantity)
                    throw new Exception($"Insufficient stock for product: {product.Name}");

                var saleItem = new SaleItem
                {
                    SaleId = sale.Id,
                    ProductId = itemDto.ProductId,
                    Barcode = product.Barcode,
                    ProductName = product.Name,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice, // Can be modified from original price
                    TotalPrice = itemDto.TotalPrice
                };

                // Update product stock - DECREASE
                product.CurrentStock -= itemDto.Quantity;
                product.UpdatedDate = DateTime.Now;
                _unitOfWork.Products.Update(product);

                sale.SaleItems.Add(saleItem);
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();
            
            return sale.Id;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateSaleAsync(SaleDto dto)
    {
        var sale = await _unitOfWork.Sales.GetByIdAsync(dto.Id);
        if (sale == null) throw new Exception("Sale not found");

        sale.SaleDate = dto.SaleDate;
        sale.Discount = dto.Discount;
        sale.TotalAmount = dto.TotalAmount;
        sale.NetAmount = dto.NetAmount;

        _unitOfWork.Sales.Update(sale);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteSaleAsync(int id)
    {
        var sale = await _unitOfWork.Sales.GetByIdAsync(id);
        if (sale == null) throw new Exception("Sale not found");

        _unitOfWork.Sales.Remove(sale);
        await _unitOfWork.CompleteAsync();
    }

    private static SaleDto MapToDto(Sale sale)
    {
        return new SaleDto
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = sale.SaleDate,
            TotalAmount = sale.TotalAmount,
            Discount = sale.Discount,
            NetAmount = sale.NetAmount,
            Items = sale.SaleItems?.Select(i => new SaleItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Barcode = i.Barcode,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList() ?? new()
        };
    }
}
