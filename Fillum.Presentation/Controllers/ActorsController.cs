using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using Fillum.Core.DTOs;
using Fillum.Service.Contracts;
using System;
using Fillum.Core.Models;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {

        private readonly IServiceManager _manager;

        public ActorsController(IServiceManager manager)
        {
            _manager = manager;
        }

        // GET: api/actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors(
                [FromQuery] PaginationParameters pagination
        )
        {
            pagination ??= new();
            var actors = await _manager.ActorService.GetAllAsync(pagination);
            return Ok(actors);
        }

        // GET: api/actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _manager.ActorService.GetAsync(id);
            if (actor == null) return NotFound();
            return Ok(actor);
        }

        // POST: api/actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto actorDto)
        {

            var actor = await _manager.ActorService.CreateAsync(actorDto);

            return CreatedAtAction(
                nameof(GetActor),
                new { id = actor.Id },
                actor
            );
        }

        [HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            try
            {
                await _manager.ActorService.AddActorToMovieAsync(movieId, actorId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }

        }

        // PUT: api/actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorDto)
        {
            await _manager.ActorService.UpdateAsync(id, actorDto);
            return NoContent();
        }

        // DELETE: api/actor/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            try
            {
                await _manager.ActorService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}