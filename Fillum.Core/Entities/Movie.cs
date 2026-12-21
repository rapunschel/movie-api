using System.Collections.Generic;

namespace Fillum.Core.Entities;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }

    public required Genre Genre { get; set; }
    public int Duration { get; set; }

    public required MovieDetails Details { get; set; }

    public ICollection<Actor> Actors { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];


}
