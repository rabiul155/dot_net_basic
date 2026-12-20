using Dot_Net_Basic.Models;

namespace Dot_Net_Basic.Repositories.Interfaces;

public interface IReviewRepository
{

  Task<List<Review>> GetAllProductReview(int productId, CancellationToken cancellationToken = default);
  Task<Review?> GetReviewById(int id, CancellationToken cancellationToken = default);

  void AddReview(Review review);

  void RemoveReview(int id);

  Task<bool> UpdateReview(int id, string comment, CancellationToken cancellationToken = default);

  Task SaveChangesAsync(CancellationToken cancellationToken = default);
}