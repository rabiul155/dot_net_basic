

using System.ComponentModel.DataAnnotations;

namespace Dot_Net_Basic.DTOs.Reviews;

public class UpdateReviewRequest
{
  [Required]
  [MaxLength(1000)]
  public string Comment { get; init; } = string.Empty;
} 