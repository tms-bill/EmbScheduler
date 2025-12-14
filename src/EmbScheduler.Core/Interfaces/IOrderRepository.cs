using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByOrderNumberAsync(string orderNumber);
    Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<Order>> GetByTenantIdAsync(int tenantId);
    Task<IEnumerable<Order>> GetByStatusAsync(int tenantId, string status);
}
