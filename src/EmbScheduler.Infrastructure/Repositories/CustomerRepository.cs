using Microsoft.EntityFrameworkCore;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Infrastructure.Data;

namespace EmbScheduler.Infrastructure.Repositories;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<IEnumerable<Customer>> GetByTenantIdAsync(int tenantId)
    {
        return await _dbSet.Where(c => c.TenantId == tenantId).ToListAsync();
    }
}
