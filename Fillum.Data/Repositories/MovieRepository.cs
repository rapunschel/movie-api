using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;
using Fillum.Core.DomainContracts;
using Microsoft.EntityFrameworkCore;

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

    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        return await _context.Movies.ToListAsync();
    }

    public async Task<Movie> GetAsync(int id)
    {
        return await _context.Movies.FindAsync(id);
    }

    public void Remove(Movie movie)
    {
        _context.Movies.Remove(movie);
    }

    public void Update(Movie movie)
    {
        _context.Movies.Update(movie);
    }
}