using System.Threading.Tasks;
using Fillum.Core.DTOs.MovieDtos;
using Fillum.Core.Models;
using Microsoft.AspNetCore.JsonPatch;

namespace Fillum.Service.Contracts;

public interface IMovieService
{

    Task<PagedResult<MovieDto>> GetAllAsync(string genre, int year, string actor, PaginationParameters pagination);
    Task<MovieDto?> GetAsync(int id, bool withActors = false);
    Task<MovieDto> CreateAsync(MovieCreateDto dto);
    Task UpdateAsync(int id, MovieUpdateDto dto);
    Task DeleteAsync(int id);
    Task PatchAsync(int id, JsonPatchDocument<MoviePatchDto> patch);
    Task<MovieDetailsDto?> GetDetailsAsync(int id);
}

