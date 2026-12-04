using Fillum.Core.Entities;

namespace Fillum.Core.DTOs;

public class MovieDto
{
    public int Id { get; set; }

    public string Title { get; set; }
    public int Year { get; set; }

    public Genre Genre { get; set; }
    public int Duration { get; set; }
}
