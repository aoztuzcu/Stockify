using Microsoft.EntityFrameworkCore;
using Stockify.Domain.Entities;
using Stockify.Domain.Interfaces;
using Stockify.Infrastructure.Data;

namespace Stockify.Infrastructure.Repositories;

public class GroupCodeRepository : Repository<GroupCode>, IGroupCodeRepository
{
    public GroupCodeRepository(StockifyDbContext context) : base(context)
    {
    }

    public async Task<GroupCode?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .Include(g => g.SubGroupCodes)
            .Include(g => g.Products)
            .FirstOrDefaultAsync(g => g.Code == code);
    }

    public async Task<IEnumerable<GroupCode>> GetActiveGroupCodesAsync()
    {
        return await _dbSet
            .Where(g => g.IsActive)
            .OrderBy(g => g.Name)
            .ToListAsync();
    }
}
