namespace Dot_Net_Basic.Models;

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    /// <summary>All products in this category.</summary>
    public List<Product> Products { get; set; } = new();
}
