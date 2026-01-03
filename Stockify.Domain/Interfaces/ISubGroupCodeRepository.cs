using Stockify.Domain.Entities;

namespace Stockify.Domain.Interfaces;

public interface ISubGroupCodeRepository : IRepository<SubGroupCode>
{
    Task<SubGroupCode?> GetByCodeAsync(string code);
    Task<IEnumerable<SubGroupCode>> GetByGroupCodeIdAsync(int groupCodeId);
    Task<IEnumerable<SubGroupCode>> GetActiveSubGroupCodesAsync();
}
