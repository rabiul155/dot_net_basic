
namespace Dot_Net_Basic.Models;

public class Review
{
  public int Id {get; set;}
  public int ProductId { get; set;}
  public Product? Product { get; set; }
  public string Comment { get; set;} = string.Empty;
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  public DateTime? UpdatedAt { get; set; }

}