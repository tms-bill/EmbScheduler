using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface IMachineRepository : IRepository<Machine>
{
    Task<Machine?> GetBySerialNumberAsync(string serialNumber);
    Task<IEnumerable<Machine>> GetByTenantIdAsync(int tenantId);
    Task<IEnumerable<Machine>> GetByStatusAsync(int tenantId, string status);
    Task<IEnumerable<Machine>> GetMaintenanceDueAsync(int tenantId);
}
