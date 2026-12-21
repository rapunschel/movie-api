using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Fillum.Core.Models;
using Fillum.Service.Contracts;

namespace Fillum.Services;

public class ReviewService : IReviewService
{

    private readonly IUnitOfWork _unitOfWork;

    public ReviewService(IUnitOfWork unit)
    {
        _unitOfWork = unit;
    }
    public async Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto)
    {
        var movie = await _unitOfWork.Movies.GetAsync(movieId, false);

        if (movie == null)
            throw new KeyNotFoundException("Movie not found.");


        var reviewCount = await _unitOfWork.Reviews.CountByMovieIdAsync(movieId);

        if (reviewCount > 10)
            throw new ValidationException(
                "A movie cannot have more than 10 reviews.");

        var review = new Review
        {
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating,
            Movie = movie
        };

        _unitOfWork.Reviews.Add(review);
        await _unitOfWork.CompleteAsync();

        return new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };
    }

    public async Task DeleteAsync(int id)
    {
        var review = await _unitOfWork.Reviews.GetAsync(id);

        if (review == null)
            throw new KeyNotFoundException("Review not found.");

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<PagedResult<ReviewDto>> GetAllByMovieIdAsync(int movieId, PaginationParameters pagination)
    {
        var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

        var reviews = (await _unitOfWork.Reviews
            .GetAllByMovieIdAsync(movieId))
            .ToList();

        var totalItems = reviews.Count;

        var totalPages = (int)Math.Ceiling(
            totalItems / (double)pagination.PageSize);

        var pagedReviews = reviews
            .OrderBy(r => r.Id)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .ToList();

        return new PagedResult<ReviewDto>
        {
            Data = pagedReviews,
            TotalItems = totalItems,
            CurrentPage = pagination.Page,
            TotalPages = totalPages,
            PageSize = pagination.PageSize
        };

    }
}
