using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class SubGroupCodeRepository : Repository<SubGroupCode>, ISubGroupCodeRepository
{
    public SubGroupCodeRepository(StockifyDbContext context) : base(context)
    {
    }

    public async Task<SubGroupCode?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .Include(s => s.GroupCode)
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Code == code);
    }

    public async Task<IEnumerable<SubGroupCode>> GetByGroupCodeIdAsync(int groupCodeId)
    {
        return await _dbSet
            .Where(s => s.GroupCodeId == groupCodeId && s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<SubGroupCode>> GetActiveSubGroupCodesAsync()
    {
        return await _dbSet
            .Include(s => s.GroupCode)
            .Where(s => s.IsActive)
            .OrderBy(s => s.GroupCode.Name)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }
}
