
namespace Fillum.Core.DTOs.MovieDtos;

public class MoviePatchDto
{
    public string? Title { get; set; }
    public int? Year { get; set; }
    public int? Duration { get; set; }
    public string? Genre { get; set; }

    public MovieDetailsPatchDto? Details { get; set; }
}

public class MovieDetailsPatchDto
{
    public string? Synopsis { get; set; }
    public string? Language { get; set; }
    public double? Budget { get; set; }
}