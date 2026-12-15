using System;

namespace Fillum.Core.Entities;

public class MovieDetails
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    public required string Synopsis { get; set; }
    public required string Language { get; set; }
    public required double Budget { get; set; }
}
