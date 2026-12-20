using Dot_Net_Basic.DTOs.Reviews;

namespace Dot_Net_Basic.Services.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<ReviewResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReviewResponse> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UpdateReviewRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
