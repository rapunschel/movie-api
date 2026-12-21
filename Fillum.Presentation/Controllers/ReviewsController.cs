using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Fillum.Core.DTOs;
using Fillum.Service.Contracts;
using System.Collections.Generic;
using Fillum.Core.Models;
using System;

namespace Fillum.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _manager;


    public ReviewsController(IServiceManager manager)
    {
        _manager = manager;
    }

    // GET: api/movies/{movieId}/reviews
    [HttpGet("~/api/movies/{movieId}/reviews")]
    public async Task<IActionResult> GetReviews(int movieId,
    [FromQuery] PaginationParameters pagination)
    {
        try
        {
            pagination ??= new();
            var reviews = await _manager.ReviewService.GetAllByMovieIdAsync(movieId, pagination);
            return Ok(reviews);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    // POST: api/movies/{movieId}/reviews
    [HttpPost("~/api/movies/{movieId}/reviews")]
    public async Task<IActionResult> PostReview(int movieId, ReviewCreateDto reviewDto)
    {
        try
        {
            var result = await _manager.ReviewService.CreateAsync(movieId, reviewDto);

            return CreatedAtAction(
                nameof(GetReviews),
                new { movieId },
                result
            );
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE: api/reviews/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        try
        {
            await _manager.ReviewService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
