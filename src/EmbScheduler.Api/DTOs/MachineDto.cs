namespace EmbScheduler.Api.DTOs;

public class MachineDto
{
    public int Id { get; set; }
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
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateMachineDto
{
    public required string Name { get; set; }
    public required string SerialNumber { get; set; }
    public required string ModelNumber { get; set; }
    public string? Manufacturer { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public required string Status { get; set; }
    public string? Location { get; set; }
}

public class UpdateMachineDto
{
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
}
