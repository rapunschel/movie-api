using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs;
using Fillum.Core.Models;

namespace Fillum.Service.Contracts;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetAllAsync(PaginationParameters pagination);
    Task<ActorDto?> GetAsync(int id);

    Task<ActorDto> CreateAsync(ActorCreateDto dto);
    Task UpdateAsync(int id, ActorUpdateDto dto);
    Task DeleteAsync(int id);

    Task AddActorToMovieAsync(int movieId, int actorId);
}
