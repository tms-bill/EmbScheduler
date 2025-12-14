using Microsoft.EntityFrameworkCore;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Infrastructure.Data;

namespace EmbScheduler.Infrastructure.Repositories;

public class TenantRepository : Repository<Tenant>, ITenantRepository
{
    public TenantRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Tenant?> GetByIdentifierAsync(string identifier)
    {
        return await _dbSet.FirstOrDefaultAsync(t => t.Identifier == identifier);
    }

    public async Task<Tenant?> GetByDomainAsync(string domain)
    {
        return await _dbSet.FirstOrDefaultAsync(t => t.Domain == domain);
    }

    public async Task<IEnumerable<Tenant>> GetActiveTenantsAsync()
    {
        return await _dbSet.Where(t => t.IsActive).ToListAsync();
    }
}
