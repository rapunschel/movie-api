using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;
using MovieApi.DTOs;
using System.Threading.Tasks;
using System.Linq;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieDbContext _context;

        public ReviewsController(MovieDbContext context)
        {
            _context = context;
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

            // TODO change
            var review = new Review
            {
                Id = movieId,
                ReviwerName = reviewDto.ReviewerName,
                Comment = reviewDto.Comment,
                Rating = reviewDto.Rating,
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
                new { movieId = movieId },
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