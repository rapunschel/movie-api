using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Data.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly MovieDbContext _context;

    public ReviewRepository(MovieDbContext context)
    {
        _context = context;
    }
    public async Task<int> CountByMovieIdAsync(int movieId)
    {
        return await _context.Reviews
            .CountAsync(r => r.MovieId == movieId);
    }
    public void Add(Review review)
    {
        _context.Reviews.Add(review);
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Reviews.AnyAsync(r => r.Id == id);
    }


    public async Task<IEnumerable<Review>> GetAllByMovieIdAsync(int movieId)
    {
        var movie = await _context.Movies
             .Include(m => m.Reviews)
             .FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie == null) return [];

        return movie.Reviews;
    }

    public async Task<Review?> GetAsync(int id)
    {
        return await _context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public void Remove(Review review)
    {
        _context.Reviews.Remove(review);
    }
}