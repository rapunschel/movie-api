using System.Collections.Generic;

namespace Fillum.Core.Entities;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }

    public Genre Genre { get; set; } = new Genre();
    public int Duration { get; set; }

    public MovieDetails Details { get; set; } = new MovieDetails();

    public ICollection<Actor> Actors { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];


}
