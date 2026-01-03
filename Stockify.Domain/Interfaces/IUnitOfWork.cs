namespace Stockify.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGroupCodeRepository GroupCodes { get; }
    ISubGroupCodeRepository SubGroupCodes { get; }
    IProductRepository Products { get; }
    IPurchaseRepository Purchases { get; }
    ISaleRepository Sales { get; }
    
    Task<int> CompleteAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
