using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;

namespace Fillum.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<Movie>> GetAllAsync(int? year, string genre, string actor);

    Task<Movie?> GetAsync(int id, bool withActors);

    Task<Movie?> GetDetailsAsync(int id);
    Task<bool> AnyAsync(int id);

    Task AddActorAsync(int id, Actor actor);
    void Add(Movie movie);
    void Update(Movie movie);
    void Remove(Movie movie);
}
