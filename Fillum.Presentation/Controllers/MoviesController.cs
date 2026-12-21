using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs.MovieDtos;
using Fillum.Core.Models;
using Fillum.Service.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.JsonPatch;

namespace Fillum.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _manager;

        public MoviesController(IServiceManager manager)
        {
            _manager = manager;
        }

        // GET: api/Movies?genre=Drama&year=2022
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string genre = "",
            [FromQuery] int year = 0,
            [FromQuery] string actor = "",
            [FromQuery] PaginationParameters pagination = null!)
        {
            pagination ??= new PaginationParameters();
            var movies = await _manager.MovieService.GetAllAsync(genre, year, actor, pagination);

            return Ok(movies);
        }




        // GET: api/Movies/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovie(
            int id,
            [FromQuery] bool withactors = false)
        {
            var movieDto = await _manager.MovieService.GetAsync(id, withactors);

            if (movieDto == null) return NotFound();
            return Ok(movieDto);
        }


        // GET: api/Movies/5/details
        [HttpGet("{id}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            var details = await _manager.MovieService.GetDetailsAsync(id);

            if (details == null) return NotFound();

            return Ok(details);
        }

        // PUT: api/Movies/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            try
            {
                await _manager.MovieService.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(
            int id,
            [FromBody] JsonPatchDocument<MoviePatchDto> patch)
        {
            if (patch == null)
                return BadRequest();
            await _manager.MovieService.PatchAsync(id, patch);
            return NoContent();
        }

        // POST: api/Movies
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IActionResult> PostMovie(MovieCreateDto dto)
        {
            try
            {
                var movie = await _manager.MovieService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetMovie),
                    new { id = movie.Id },
                    movie
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        // DELETE: api/Movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            try
            {
                await _manager.MovieService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }


    }
}
