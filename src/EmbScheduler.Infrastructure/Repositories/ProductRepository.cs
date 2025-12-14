using Microsoft.EntityFrameworkCore;
using EmbScheduler.Core.Entities;
using EmbScheduler.Core.Interfaces;
using EmbScheduler.Infrastructure.Data;

namespace EmbScheduler.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetBySkuAsync(string sku)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Sku == sku);
    }

    public async Task<IEnumerable<Product>> GetByTenantIdAsync(int tenantId)
    {
        return await _dbSet.Where(p => p.TenantId == tenantId).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int tenantId, string category)
    {
        return await _dbSet.Where(p => p.TenantId == tenantId && p.Category == category).ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetActiveProductsAsync(int tenantId)
    {
        return await _dbSet.Where(p => p.TenantId == tenantId && p.IsActive).ToListAsync();
    }
}
