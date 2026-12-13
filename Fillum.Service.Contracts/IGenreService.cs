using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs;
using Fillum.Core.DTOs.GenreDtos;

namespace Fillum.Service.Contracts;

public interface IGenreService
{
    Task<IEnumerable<GenreDto>> GetAllAsync();
    Task<GenreDto?> GetByNameAsync(string name);
    Task<GenreDto?> GetAsync(int id);

    Task CreateAsync(GenreCreateDto dto);
    Task UpdateAsync(int id, GenreUpdateDto dto);
    Task DeleteAsync(int id);
}
