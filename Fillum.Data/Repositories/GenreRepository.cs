using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Data.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly MovieDbContext _context;

    public GenreRepository(MovieDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Genre>> GetAllAsync()
    {
        return await _context.Genres.ToListAsync();
    }

    public async Task<Genre?> GetAsync(int id)
    {
        return await _context.Genres
            .FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<Genre?> GetByNameAsync(string name)
    {
        return await _context.Genres
            .FirstOrDefaultAsync(g => g.Name.ToLower() == name.ToLower());
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await _context.Genres
            .AnyAsync(g => g.Id == id);
    }

    public void Add(Genre genre)
    {
        _context.Genres.Add(genre);
    }

    public void Update(Genre genre)
    {
        _context.Genres.Update(genre);
    }

    public void Remove(Genre genre)
    {
        _context.Genres.Remove(genre);
    }
}