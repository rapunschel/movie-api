using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Fillum.Core.DomainContracts;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;


        public ReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/movies/{movieId}/reviews
        [HttpGet("~/api/movies/{movieId}/reviews")]
        public async Task<IActionResult> GetReviews(int movieId)
        {
            var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

            if (!movieExists)
            {
                return NotFound("Movie not found.");
            }

            var reviews = (await _unitOfWork.Reviews.GetAllByMovieIdAsync(movieId))
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .ToList();

            return Ok(reviews);
        }

        // POST: api/movies/{movieId}/reviews
        [HttpPost("~/api/movies/{movieId}/reviews")]
        public async Task<IActionResult> PostReview(int movieId, ReviewCreateDto reviewDto)
        {
            var movie = await _unitOfWork.Movies.GetAsync(movieId, false);

            if (movie == null)
            {
                return NotFound("Movie not found.");
            }

            var review = new Review
            {
                ReviewerName = reviewDto.ReviewerName,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating,
                Movie = movie
            };

            _unitOfWork.Reviews.Add(review);
            await _unitOfWork.CompleteAsync();

            var result = new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };

            return CreatedAtAction(
                nameof(GetReviews),
                new { movieId },
                result
            );
        }

        // DELETE: api/reviews/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}