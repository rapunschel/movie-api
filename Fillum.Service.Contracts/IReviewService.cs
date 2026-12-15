using System.Collections.Generic;
using System.Threading.Tasks;
using Fillum.Core.DTOs;
namespace Fillum.Service.Contracts;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>> GetAllByMovieIdAsync(int movieId);

    Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);
    Task DeleteAsync(int id);
}
