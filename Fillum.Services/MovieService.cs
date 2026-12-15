using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.DTOs;
using Fillum.Core.DTOs.MovieDtos;
using Fillum.Core.Entities;
using Fillum.Service.Contracts;

namespace Fillum.Services;

public class MovieService : IMovieService
{

    private readonly IUnitOfWork _unitOfWork;
    public MovieService(IUnitOfWork unit)
    {
        _unitOfWork = unit;
    }
    public async Task<MovieDto> CreateAsync(MovieCreateDto dto)
    {
        var genre = await _unitOfWork.Genres.GetByNameAsync(dto.Genre);

        if (genre == null)
            throw new ArgumentException("Genre does not exist.");

        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Genre = genre,
            Duration = dto.Duration,
            Details = new MovieDetails
            {
                Synopsis = dto.Details!.Synopsis,
                Language = dto.Details.Language,
                Budget = dto.Details.Budget
            }
        };
        _unitOfWork.Movies.Add(movie);
        await _unitOfWork.CompleteAsync();


        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            Duration = movie.Duration,
            Actors = null
        };
    }

    public async Task DeleteAsync(int id)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id, false);

        if (movie == null)
            throw new KeyNotFoundException("Movie not found.");

        _unitOfWork.Movies.Remove(movie);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<IEnumerable<MovieDto>> GetAllAsync(string genre, int year, string actor)
    {
        var movies = (await _unitOfWork.Movies.GetAllAsync(year, genre, actor)).Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Genre = m.Genre.Name,
            Duration = m.Duration
        }).ToList();

        return movies;

    }

    public async Task<MovieDto?> GetAsync(int id, bool withActors = false)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id, withActors);

        if (movie == null)
            return null;

        var movieDto = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            Duration = movie.Duration
        };

        if (withActors)
        {
            movieDto.Actors = movie.Actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList();
        }

        return movieDto;
    }



    public async Task<MovieDetailsDto?> GetDetailsAsync(int id)
    {
        var movie = await _unitOfWork.Movies.GetDetailsAsync(id);

        if (movie == null) return null;

        var details = new MovieDetailsDto
        {
            Id = movie.Details.Id,
            Synopsis = movie.Details.Synopsis,
            Language = movie.Details.Language,
            Budget = movie.Details.Budget,
            Reviews = movie.Reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList(),

            Actors = movie.Actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear,
            }).ToList()
        };

        return details;
    }

    public async Task UpdateAsync(int id, MovieUpdateDto dto)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id, withActors: false);

        if (movie == null)
            throw new KeyNotFoundException("Movie not found.");

        var genre = await _unitOfWork.Genres.GetByNameAsync(dto.Genre);

        if (genre == null)
            throw new ArgumentException("Genre does not exist.");

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Genre = genre;
        movie.Duration = dto.Duration;

        await _unitOfWork.CompleteAsync();
    }
}
