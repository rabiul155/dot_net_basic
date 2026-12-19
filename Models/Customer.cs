namespace Dot_Net_Basic.Models;

public class Customer
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>All orders placed by this customer.</summary>
    public List<Order> Orders { get; set; } = new();
}
