namespace EmbScheduler.Core.Entities;

public class Customer : BaseEntity, ITenantEntity
{
    public int TenantId { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Country { get; set; }

    public Tenant? Tenant { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
