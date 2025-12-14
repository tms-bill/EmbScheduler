using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface ITenantRepository : IRepository<Tenant>
{
    Task<Tenant?> GetByIdentifierAsync(string identifier);
    Task<Tenant?> GetByDomainAsync(string domain);
    Task<IEnumerable<Tenant>> GetActiveTenantsAsync();
}
