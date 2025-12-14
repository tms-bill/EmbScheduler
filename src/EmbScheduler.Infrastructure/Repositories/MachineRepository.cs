using Microsoft.EntityFrameworkCore;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Infrastructure.Data;

namespace EmbScheduler.Infrastructure.Repositories;

public class MachineRepository : Repository<Machine>, IMachineRepository
{
    public MachineRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Machine?> GetBySerialNumberAsync(string serialNumber)
    {
        return await _dbSet.FirstOrDefaultAsync(m => m.SerialNumber == serialNumber);
    }

    public async Task<IEnumerable<Machine>> GetByTenantIdAsync(int tenantId)
    {
        return await _dbSet.Where(m => m.TenantId == tenantId).ToListAsync();
    }

    public async Task<IEnumerable<Machine>> GetByStatusAsync(int tenantId, string status)
    {
        return await _dbSet.Where(m => m.TenantId == tenantId && m.Status == status).ToListAsync();
    }

    public async Task<IEnumerable<Machine>> GetMaintenanceDueAsync(int tenantId)
    {
        var today = DateTime.UtcNow.Date;
        return await _dbSet.Where(m => m.TenantId == tenantId &&
                                      m.NextMaintenanceDate.HasValue &&
                                      m.NextMaintenanceDate.Value.Date <= today)
                          .ToListAsync();
    }
}
