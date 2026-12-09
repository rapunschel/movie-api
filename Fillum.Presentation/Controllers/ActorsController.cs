using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Fillum.Core.DomainContracts;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {

        private readonly IUnitOfWork _unitOfWork;

        public ActorsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
        {

            var query = await _unitOfWork.Actors.GetAllAsync();
            var actors = query.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList();

            return Ok(actors);
        }

        // GET: api/actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var entity = await _unitOfWork.Actors.GetAsync(id);

            if (entity == null)
            {
                return NotFound();
            }
            var actor = new ActorDto
            {
                Id = entity.Id,
                Name = entity.Name,
                BirthYear = entity.BirthYear
            };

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

            await _unitOfWork.Actors.AddAsync(actor);

            var result = new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };

            return CreatedAtAction(
                nameof(GetActor),
                new { id = actor.Id },
                result
            );
        }

        [HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.GetAsync(movieId, withActors: true);

            if (movie == null) return NotFound("Movie not found");

            var actor = await _unitOfWork.Actors.GetAsync(actorId);

            if (actor == null) return NotFound("Actor not found");

            if (movie.Actors.Any(a => a.Id == actorId)) return BadRequest("Actor is already in this omovie");

            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();


            return NoContent();
        }

        // PUT: api/actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorDto)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            actor.Name = actorDto.Name;
            actor.BirthYear = actorDto.BirthYear;

            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/actor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);

            if (actor == null)
            {
                return NotFound();
            }
            _unitOfWork.Actors.Remove(actor);
            return NoContent();
        }
    }
}