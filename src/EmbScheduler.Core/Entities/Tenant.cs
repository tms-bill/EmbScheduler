namespace EmbScheduler.Core.Entities;

public class Tenant : BaseEntity
{
    public required string Name { get; set; }
    public required string Identifier { get; set; }
    public string? ConnectionString { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Domain { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Machine> Machines { get; set; } = new List<Machine>();
}
