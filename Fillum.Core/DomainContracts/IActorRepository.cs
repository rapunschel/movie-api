using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;

namespace Fillum.Core.DomainContracts;

public interface IActorRepository
{
    Task<IEnumerable<Actor>> GetAllAsync();
    Task<Actor?> GetAsync(int id);
    Task<bool> AnyAsync(int id);

    Task AddAsync(Actor actor);
    void Update(Actor actor);
    void Remove(Actor actor);

    Task<bool> AddActorToMovieAsync(int movieId, int actorId);
}