using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Fillum.Data;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly MovieDbContext _context;

        public ActorsController(MovieDbContext context)
        {
            _context = context;
        }

        // GET: api/actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
        {

            var actors = await _context.Actors
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })
                .ToListAsync();

            return Ok(actors);
        }

        // GET: api/actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _context.Actors
                .Where(a => a.Id == id)
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })
                .FirstOrDefaultAsync();

            if (actor == null)
            {
                return NotFound();
            }

            return Ok(actor);
        }

        // POST: api/actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actorDto)
        {
            var actor = new Actor
            {
                Name = actorDto.Name,
                BirthYear = actorDto.BirthYear
            };

            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetActor),
                new { id = actor.Id },
                actorDto
            );
        }

        [HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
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

        // PUT: api/actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorDto)
        {
            var actor = await _context.Actors.FindAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            actor.Name = actorDto.Name;
            actor.BirthYear = actorDto.BirthYear;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/actor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var actor = await _context.Actors.FindAsync(id);

            if (actor == null)
            {
                return NotFound();
            }

            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}