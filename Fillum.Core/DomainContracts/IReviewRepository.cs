using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.Entities;

namespace Fillum.Core.DomainContracts;

public interface IReviewRepository
{
    Task<IEnumerable<Review>> GetAllByMovieIdAsync(int movieId);
    Task<Review?> GetAsync(int id);
    Task<int> CountByMovieIdAsync(int movieId);
    Task<bool> AnyAsync(int id);

    void Add(Review review);
    void Remove(Review review);
}
