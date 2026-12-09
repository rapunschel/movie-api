using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;
using Fillum.Data;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Fillum.Core.DomainContracts;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieDbContext _context;
        private readonly IReviewRepository _reviewRepository;


        public ReviewsController(MovieDbContext context, IReviewRepository reviewRepository)
        {
            _context = context;
            _reviewRepository = reviewRepository;
        }

        // GET: api/movies/{movieId}/reviews
        [HttpGet("~/api/movies/{movieId}/reviews")]
        public async Task<IActionResult> GetReviews(int movieId)
        {
            var movieExists = await _context.Movies
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                return NotFound("Movie not found.");
            }

            var reviews = await _context.Reviews
                .Where(r => r.Id == movieId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviwerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .ToListAsync();

            return Ok(reviews);
        }

        // POST: api/movies/{movieId}/reviews
        [HttpPost("~/api/movies/{movieId}/reviews")]
        public async Task<IActionResult> PostReview(int movieId, ReviewCreateDto reviewDto)
        {
            var movie = await _context.Movies.FindAsync(movieId);

            if (movie == null)
            {
                return NotFound("Movie not found.");
            }

            var review = new Review
            {
                ReviwerName = reviewDto.ReviewerName,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating,
                movie = movie
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            var result = new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviwerName,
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
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}