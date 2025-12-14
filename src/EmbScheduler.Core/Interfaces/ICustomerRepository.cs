using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
    Task<IEnumerable<Customer>> GetByTenantIdAsync(int tenantId);
}
