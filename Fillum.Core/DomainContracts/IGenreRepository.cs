using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;

namespace Fillum.Core.DomainContracts;

public interface IGenreRepository
{
    Task<IEnumerable<Genre>> GetAllAsync();
    Task<Genre?> GetByNameAsync(string name);
    Task<Genre?> GetAsync(int id);
    Task<bool> AnyAsync(int id);

    void Add(Genre genre);
    void Update(Genre genre);
    void Remove(Genre genre);
}