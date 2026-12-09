using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Fillum.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieDbContext _context;
        private readonly IMovieRepository _movieRepository;

        public MoviesController(MovieDbContext context, IMovieRepository movieRepository)
        {
            _context = context;
            _movieRepository = movieRepository;

        }

        // GET: api/Movies?genre=Drama&year=2022
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string genre = "",
            [FromQuery] int? year = null,
            [FromQuery] string actor = "")
        {
            var movies = (await _movieRepository.GetAllAsync(year, genre, actor)).Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration
            }).ToList();

            return Ok(movies);
        }

        // GET: api/Movies/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(
            int id,
            [FromQuery] bool withactors = false)
        {
            var movie = await _movieRepository.GetAsync(id, withActors: withactors);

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
            var movie = await _movieRepository.GetDetailsAsync(id);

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
                    ReviewerName = r.ReviwerName,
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
                Duration = dto.Duration,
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
