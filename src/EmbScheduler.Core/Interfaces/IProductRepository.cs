using EmbScheduler.Core.Entities;

namespace EmbScheduler.Core.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetBySkuAsync(string sku);
    Task<IEnumerable<Product>> GetByTenantIdAsync(int tenantId);
    Task<IEnumerable<Product>> GetByCategoryAsync(int tenantId, string category);
    Task<IEnumerable<Product>> GetActiveProductsAsync(int tenantId);
}
