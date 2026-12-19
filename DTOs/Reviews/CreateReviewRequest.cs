

using System.ComponentModel.DataAnnotations;

namespace Dot_Net_Basic.DTOs.Reviews;

public class CreateReviewRequest
{
  [Required]
  [Range(1, int.MaxValue)]
  public int ProductId { get; init; }
  [Required]
  [MaxLength(1000)]
  public string Comment { get; init; } = string.Empty;

}