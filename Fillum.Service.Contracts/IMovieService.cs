using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs.GenreDtos;
using Fillum.Core.DTOs.MovieDtos;
using Fillum.Core.Entities;

namespace Fillum.Service.Contracts;

public interface IMovieService
{

    Task<IEnumerable<MovieDto>> GetAllAsync(string genre, int year, string actor);
    Task<MovieDto?> GetAsync(int id, bool withActors = false);
    Task<MovieDto> CreateAsync(MovieCreateDto dto);
    Task UpdateAsync(int id, MovieUpdateDto dto);
    Task DeleteAsync(int id);
    Task<MovieDetailsDto?> GetDetailsAsync(int id);
}

