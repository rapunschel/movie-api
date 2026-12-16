using System.Threading.Tasks;
using Fillum.Core.DTOs;
using Fillum.Core.Models;
namespace Fillum.Service.Contracts;

public interface IReviewService
{
    Task<PagedResult<ReviewDto>> GetAllByMovieIdAsync(int movieId, PaginationParameters pagination);

    Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto);
    Task DeleteAsync(int id);
}
