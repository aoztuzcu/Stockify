using Microsoft.EntityFrameworkCore.Storage;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly StockifyDbContext _context;
    private IDbContextTransaction? _transaction;

    public IGroupCodeRepository GroupCodes { get; }
    public ISubGroupCodeRepository SubGroupCodes { get; }
    public IProductRepository Products { get; }
    public IPurchaseRepository Purchases { get; }
    public ISaleRepository Sales { get; }

    public UnitOfWork(
        StockifyDbContext context,
        IGroupCodeRepository groupCodes,
        ISubGroupCodeRepository subGroupCodes,
        IProductRepository products,
        IPurchaseRepository purchases,
        ISaleRepository sales)
    {
        _context = context;
        GroupCodes = groupCodes;
        SubGroupCodes = subGroupCodes;
        Products = products;
        Purchases = purchases;
        Sales = sales;
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
