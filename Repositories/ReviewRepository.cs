using Dot_Net_Basic.Data;
using Dot_Net_Basic.Helpers;
using Dot_Net_Basic.Models;
using Dot_Net_Basic.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dot_Net_Basic.Repositories;

public class ReviewRepository : IReviewRepository
{
 private readonly AppDbContext _context;

  public ReviewRepository(AppDbContext context)
  {
    _context = context;
  }

  public async Task<List<Review>> GetAllProductReview(int productId, CancellationToken cancellationToken = default)
  {
    return await _context.Reviews.AsNoTracking().Where(r => r.ProductId == productId).ToListAsync(cancellationToken);
  }

  public async Task<Review?> GetReviewById(int id, CancellationToken cancellationToken = default)
  {
    return await _context.Reviews.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
  }

  public void AddReview(Review review)
  {
    _context.Reviews.Add(review);
  }

  public void RemoveReview(int id)
  {
    var review = _context.Reviews.Find(id);
    if (review != null)
    {
      _context.Reviews.Remove(review);
    } else
    {
      throw new NotFoundException(nameof(Review), id);
    }

  }

  public async Task<bool> UpdateReview(int id, string comment, CancellationToken cancellationToken = default)
  {
    var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    if (review == null)
    {
      return false;
    }

    review.Comment = comment;
    review.UpdatedAt = DateTime.UtcNow;
    await _context.SaveChangesAsync(cancellationToken);
    return true;
  } 

  public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    => _context.SaveChangesAsync(cancellationToken);
}
