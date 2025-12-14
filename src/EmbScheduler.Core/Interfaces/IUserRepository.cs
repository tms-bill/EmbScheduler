using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<IEnumerable<User>> GetByTenantIdAsync(int tenantId);
    Task<IEnumerable<User>> GetActiveUsersAsync(int tenantId);
}
