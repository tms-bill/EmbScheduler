using Microsoft.EntityFrameworkCore;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Infrastructure.Data;

namespace EmbScheduler.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<IEnumerable<User>> GetByTenantIdAsync(int tenantId)
    {
        return await _dbSet.Where(u => u.TenantId == tenantId).ToListAsync();
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync(int tenantId)
    {
        return await _dbSet.Where(u => u.TenantId == tenantId && u.IsActive).ToListAsync();
    }
}
