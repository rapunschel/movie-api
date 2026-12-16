using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs.GenreDtos;
using Fillum.Core.DTOs.MovieDtos;
using Fillum.Core.Entities;
using Fillum.Core.Models;

namespace Fillum.Service.Contracts;

public interface IMovieService
{

    Task<PagedResult<MovieDto>> GetAllAsync(string genre, int year, string actor, PaginationParameters pagination);
    Task<MovieDto?> GetAsync(int id, bool withActors = false);
    Task<MovieDto> CreateAsync(MovieCreateDto dto);
    Task UpdateAsync(int id, MovieUpdateDto dto);
    Task DeleteAsync(int id);
    Task<MovieDetailsDto?> GetDetailsAsync(int id);
}

