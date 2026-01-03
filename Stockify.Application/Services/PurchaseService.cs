using Stockify.Application.DTOs;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;

namespace Stockify.Application.Services;

public interface IPurchaseService
{
    Task<IEnumerable<PurchaseDto>> GetAllPurchasesAsync();
    Task<PurchaseDto?> GetPurchaseByIdAsync(int id);
    Task<IEnumerable<PurchaseDto>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<int> CreatePurchaseAsync(PurchaseDto dto);
    Task UpdatePurchaseAsync(PurchaseDto dto);
    Task DeletePurchaseAsync(int id);
}

public class PurchaseService : IPurchaseService
{
    private readonly IUnitOfWork _unitOfWork;

    public PurchaseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<PurchaseDto>> GetAllPurchasesAsync()
    {
        var purchases = await _unitOfWork.Purchases.GetAllAsync();
        return purchases.Select(MapToDto);
    }

    public async Task<PurchaseDto?> GetPurchaseByIdAsync(int id)
    {
        var purchase = await _unitOfWork.Purchases.GetPurchaseWithItemsAsync(id);
        return purchase != null ? MapToDto(purchase) : null;
    }

    public async Task<IEnumerable<PurchaseDto>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var purchases = await _unitOfWork.Purchases.GetPurchasesByDateRangeAsync(startDate, endDate);
        return purchases.Select(MapToDto);
    }

    public async Task<int> CreatePurchaseAsync(PurchaseDto dto)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var purchaseNumber = await _unitOfWork.Purchases.GeneratePurchaseNumberAsync();
            
            var purchase = new Purchase
            {
                PurchaseNumber = purchaseNumber,
                PurchaseDate = dto.PurchaseDate,
                SupplierName = dto.SupplierName,
                TotalAmount = dto.Items.Sum(i => i.TotalPrice),
                Description = dto.Description
            };

            await _unitOfWork.Purchases.AddAsync(purchase);
            await _unitOfWork.CompleteAsync();

            foreach (var itemDto in dto.Items)
            {
                var purchaseItem = new PurchaseItem
                {
                    PurchaseId = purchase.Id,
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.TotalPrice
                };

                // Update product stock - INCREASE
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product != null)
                {
                    product.CurrentStock += itemDto.Quantity;
                    product.UpdatedDate = DateTime.Now;
                    _unitOfWork.Products.Update(product);
                }

                purchase.PurchaseItems.Add(purchaseItem);
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();
            
            return purchase.Id;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdatePurchaseAsync(PurchaseDto dto)
    {
        var purchase = await _unitOfWork.Purchases.GetByIdAsync(dto.Id);
        if (purchase == null) throw new Exception("Purchase not found");

        purchase.PurchaseDate = dto.PurchaseDate;
        purchase.SupplierName = dto.SupplierName;
        purchase.Description = dto.Description;
        purchase.TotalAmount = dto.TotalAmount;

        _unitOfWork.Purchases.Update(purchase);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeletePurchaseAsync(int id)
    {
        var purchase = await _unitOfWork.Purchases.GetByIdAsync(id);
        if (purchase == null) throw new Exception("Purchase not found");

        _unitOfWork.Purchases.Remove(purchase);
        await _unitOfWork.CompleteAsync();
    }

    private static PurchaseDto MapToDto(Purchase purchase)
    {
        return new PurchaseDto
        {
            Id = purchase.Id,
            PurchaseNumber = purchase.PurchaseNumber,
            PurchaseDate = purchase.PurchaseDate,
            SupplierName = purchase.SupplierName,
            TotalAmount = purchase.TotalAmount,
            Description = purchase.Description,
            Items = purchase.PurchaseItems?.Select(i => new PurchaseItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? "",
                StockCode = i.Product?.StockCode ?? "",
                Barcode = i.Product?.Barcode ?? "",
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList() ?? new()
        };
    }
}
