using System;

namespace Fillum.Core.Entities;

public class MovieDetails
{
    public int Id { get; set; }
    public string Synopsis { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public double Budget { get; set; } = 0;
}
