namespace EmbScheduler.Core.Entities;

public class Machine : BaseEntity, ITenantEntity
{
    public int TenantId { get; set; }
    public required string Name { get; set; }
    public required string SerialNumber { get; set; }
    public required string ModelNumber { get; set; }
    public string? Manufacturer { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public required string Status { get; set; }
    public string? Location { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public string? Notes { get; set; }

    public Tenant? Tenant { get; set; }
}
