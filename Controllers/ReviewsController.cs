using Dot_Net_Basic.DTOs.Reviews;
using Dot_Net_Basic.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Dot_Net_Basic.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    /// <summary>GET api/reviews?productId=1 (productId is required)</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReviewResponse>>> GetByProductId(
        [FromQuery, BindRequired] int productId,
        CancellationToken cancellationToken)
    {
        var reviews = await _reviewService.GetByProductIdAsync(
            productId,
            cancellationToken
        );

        return Ok(reviews);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var review = await _reviewService.GetByIdAsync(
            id,
            cancellationToken
        );

        return Ok(review);
    }

    [HttpPost]
    public async Task<ActionResult<ReviewResponse>> Create(
        CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var review = await _reviewService.CreateAsync(
            request,
            cancellationToken
        );

        return CreatedAtAction(nameof(GetById), new { id = review.Id }, review);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateReviewRequest request,
        CancellationToken cancellationToken)
    {
        await _reviewService.UpdateAsync(
            id,
            request,
            cancellationToken
        );

        var review = await _reviewService.GetByIdAsync(
            id,
            cancellationToken
        );

        return Ok(review);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _reviewService.DeleteAsync(
            id,
            cancellationToken
        );

        return NoContent();
    }
}
