using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Models;
using MovieApi.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace MovieApi.Controllers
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