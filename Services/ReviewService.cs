using Dot_Net_Basic.Helpers;
using Dot_Net_Basic.DTOs.Reviews;
using Dot_Net_Basic.Models;
using Dot_Net_Basic.Repositories.Interfaces;
using Dot_Net_Basic.Services.Interfaces;

namespace Dot_Net_Basic.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IProductService _productService;

    public ReviewService(IReviewRepository reviewRepository, IProductService productService)
    {
        _reviewRepository = reviewRepository;
        _productService = productService;
    }

    public async Task<IReadOnlyList<ReviewResponse>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        // Throws NotFoundException (404) if the product does not exist.
        await _productService.GetByIdAsync(productId, cancellationToken);

        var reviews = await _reviewRepository.GetAllProductReview(productId, cancellationToken);
        return reviews.Select(ReviewResponse.FromEntity).ToList();
    }

    public async Task<ReviewResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var review = await _reviewRepository.GetReviewById(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Review), id);
        return ReviewResponse.FromEntity(review);
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, CancellationToken cancellationToken = default)
    {
        var products = await _productService.GetByIdsAsync([request.ProductId], cancellationToken);
        if (products.Count == 0)
        {
            throw new BadRequestException($"Product with id '{request.ProductId}' does not exist.");
        }

        var review = new Review
        {
            ProductId = request.ProductId,
            Comment = request.Comment
        };

        _reviewRepository.AddReview(review);
        await _reviewRepository.SaveChangesAsync(cancellationToken);

        return ReviewResponse.FromEntity(review);
    }

    public async Task UpdateAsync(int id, UpdateReviewRequest request, CancellationToken cancellationToken = default)
    {
        // UpdateReview saves by itself, so there is no SaveChangesAsync call here.
        if (!await _reviewRepository.UpdateReview(id, request.Comment, cancellationToken))
        {
            throw new NotFoundException(nameof(Review), id);
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        // RemoveReview throws NotFoundException if the review does not exist.
        _reviewRepository.RemoveReview(id);
        await _reviewRepository.SaveChangesAsync(cancellationToken);
    }
}
