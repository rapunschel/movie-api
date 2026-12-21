using Xunit;
using Moq;
using Fillum.Services;
using Fillum.Core.DomainContracts;
using Fillum.Core.Entities;
using Fillum.Core.DTOs.MovieDtos;

namespace Fillum.Tests;

public class MovieServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMovieRepository> _movieRepositoryMock;
    private readonly Mock<IGenreRepository> _genreRepositoryMock;
    private readonly MovieService _movieService;

    public MovieServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _movieRepositoryMock = new Mock<IMovieRepository>();
        _genreRepositoryMock = new Mock<IGenreRepository>();

        _unitOfWorkMock
            .Setup(u => u.Movies)
            .Returns(_movieRepositoryMock.Object);

        _unitOfWorkMock
            .Setup(u => u.Genres)
            .Returns(_genreRepositoryMock.Object);

        _movieService = new MovieService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenTitleAlreadyExists_ThrowsArgumentException()
    {
        var dto = new MovieCreateDto
        {
            Title = "Inception",
            Genre = "Action"
        };

        _unitOfWorkMock
            .Setup(u => u.Movies.MovieExists(dto.Title))
            .Returns(true);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _movieService.CreateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenMovieDoesNotExist_ThrowsKeyNotFoundException()
    {
        _unitOfWorkMock
            .Setup(u => u.Movies.GetAsync(1, false))
            .ReturnsAsync((Movie?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _movieService.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_WhenMovieExists_CallsCompleteAsync()
    {
        var movie = new Movie
        {
            Id = 1,
            Title = "Inception",
            Genre = new Genre { Name = "Science Fiction" },
            Details = new MovieDetails
            {
                Synopsis = "A thief enters people's dreams.",
                Language = "English",
                Budget = 160_000_000
            }
        };
        _unitOfWorkMock
            .Setup(u => u.Movies.GetAsync(1, false))
            .ReturnsAsync(movie);

        await _movieService.DeleteAsync(1);

        _unitOfWorkMock.Verify(
            u => u.CompleteAsync(),
            Times.Once);
    }
}