namespace Dot_Net_Basic.Models;

public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    /// <summary>Optional category of the product.</summary>
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>All reviews written for this product.</summary>
    public List<Review> Reviews { get; set; } = new();

    /// <summary>All order lines that contain this product.</summary>
    public List<OrderItem> OrderItems { get; set; } = new();
}
