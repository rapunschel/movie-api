using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi;
using MovieApi.DTOs;
using MovieApi.Models;

namespace MovieApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieDbContext _context;

        public MoviesController(MovieDbContext context)
        {
            _context = context;
        }

        // GET: api/Movies?genre=Drama&year=2022
#nullable enable
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string? genre,
            [FromQuery] int? year,
            [FromQuery] string? actor)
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

            var movies = await query.Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration
            }).ToListAsync();

            return Ok(movies);
        }

        // GET: api/Movies/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(
            int id,
            [FromQuery] bool withactors = false)
        {
            var query = _context.Movies.Include(m => m.Genre).AsQueryable();
            if (withactors)
            {
                query = query.Include(m => m.Actors);
            }

            var movie = await query.FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            var movieDto = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Genre = movie.Genre,
                Duration = movie.Duration
            };

            if (withactors)
            {
                return Ok(new
                {
                    Movie = movieDto,
                    Actors = movie.Actors.Select(a => new ActorDto
                    {
                        Id = a.Id,
                        Name = a.Name,
                        BirthYear = a.BirthYear
                    }).ToList()
                });
            }

            return Ok(movieDto);
        }


        // GET: api/Movies/5/details
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var movie = await _context.Movies
                                .Include(m => m.Reviews)
                                .Include(m => m.Actors)
                                .Include(m => m.Details)
                                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            var details = new MovieDetailsDto
            {
                Id = movie.Details.Id,
                Synopsis = movie.Details.Synopsis,
                Language = movie.Details.Language,
                Budget = movie.Details.Budget,
                Reviews = movie.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviwerName = r.ReviwerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                }).ToList(),

                Actors = movie.Actors.Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear,
                }).ToList()
            };
            return Ok(details);
        }

        // PUT: api/Movies/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Name.ToLower() == dto.Genre.ToLower());

            if (genre == null)
            {
                return BadRequest("Genre does not exist.");
            }

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Genre = genre;
            movie.Duration = dto.Duration;

            await _context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPost("{movieId}/actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            var movie = await _context.Movies.Include(m => m.Actors).FirstOrDefaultAsync(m => m.Id == movieId);
            if (movie == null) return NotFound("Movie not found");

            var actor = await _context.Actors.FirstOrDefaultAsync(a => a.Id == actorId);
            if (actor == null) return NotFound("Actor not found");

            if (movie.Actors.Any(a => a.Id == actorId)) return BadRequest("Actor is already in this omovie");

            movie.Actors.Add(actor);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        // POST: api/Movies
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostMovie(MovieCreateDto dto)
        {
            var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Name == dto.Genre);

            if (genre == null)
            {
                return BadRequest("Genre does not exist.");
            }

            var movie = new Movie
            {
                Title = dto.Title,
                Year = dto.Year,
                Genre = genre,
                Duration = dto.Duration
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetMovie),
                new { id = movie.Id },
                movie
            );
        }
        // DELETE: api/Movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }


    }
}
