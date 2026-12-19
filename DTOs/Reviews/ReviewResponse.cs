
using Dot_Net_Basic.Models;

namespace Dot_Net_Basic.DTOs.Reviews;

public record ReviewResponse(
    int Id,
    int ProductId,
    string Comment,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static ReviewResponse FromEntity(Review review) => new(
        review.Id,
        review.ProductId,
        review.Comment,
        review.CreatedAt,
        review.UpdatedAt);
}

