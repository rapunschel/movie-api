using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;
using Fillum.Core.DomainContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Fillum.Data.Repositories;

public class MovieRepository : IMovieRepository
{
    private readonly MovieDbContext _context;

    public MovieRepository(MovieDbContext context)
    {
        _context = context;
    }

    public void Add(Movie movie)
    {
        _context.Movies.Add(movie);
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Movies.AnyAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Movie>> GetAllAsync(int? year, string genre, string actor)
    {
        var query = _context.Movies.AsQueryable();

        if (!string.IsNullOrEmpty(genre))
        {
            query = query.Where(m => m.Genre.Name == genre);
        }

        if (year.HasValue)
        {
            query = query.Where(m => m.Year == year.Value);
        }

        if (!string.IsNullOrEmpty(actor))
        {
            query = query.Where(m => m.Actors.Any(a => a.Name == actor));
        }
        return await _context.Movies.ToListAsync();
    }

    public async Task<Movie?> GetDetailsAsync(int id)
    {
        return await _context.Movies
                                .Include(m => m.Reviews)
                                .Include(m => m.Actors)
                                .Include(m => m.Details)
                                .FirstOrDefaultAsync(m => m.Id == id);
    }


    public async Task<Movie?> GetAsync(int id, bool withActors = false)
    {
        var query = _context.Movies.Include(m => m.Genre).AsQueryable();
        if (withActors)
        {
            query = query.Include(m => m.Actors);
        }
        var movie = await query.FirstOrDefaultAsync(m => m.Id == id);

        return movie;
    }



    public void Remove(Movie movie)
    {
        _context.Movies.Remove(movie);
    }

    public void Update(Movie movie)
    {
        _context.Movies.Update(movie);
    }

    public async Task AddActorAsync(int id, Actor actor)
    {
        var movie = await GetAsync(id);
        if (movie == null) return;
        movie.Actors.Add(actor);
        await _context.SaveChangesAsync();
    }
}