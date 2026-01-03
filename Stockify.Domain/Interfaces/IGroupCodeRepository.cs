using Stockify.Domain.Entities;

namespace Stockify.Domain.Interfaces;

public interface IGroupCodeRepository : IRepository<GroupCode>
{
    Task<GroupCode?> GetByCodeAsync(string code);
    Task<IEnumerable<GroupCode>> GetActiveGroupCodesAsync();
}
