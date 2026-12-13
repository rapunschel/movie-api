using Fillum.Core.Entities;

namespace Fillum.Core.DTOs.MovieDtos;

public class MovieDto
{
    public int Id { get; set; }

    public required string Title { get; set; }
    public int Year { get; set; }

    public required Genre Genre { get; set; }
    public int Duration { get; set; }
}
