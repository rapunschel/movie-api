using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;

namespace Fillum.Core.DomainContracts;

public interface IMovieRepository
{
    Task<IEnumerable<Movie>> GetAllAsync();
    Task<Movie> GetAsync(int id);
    Task<bool> AnyAsync(int id);

    void Add(Movie movie);
    void Update(Movie movie);
    void Remove(Movie movie);
}
