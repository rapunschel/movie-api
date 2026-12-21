using System.Collections.Generic;

namespace Fillum.Core.Entities;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int BirthYear { get; set; }
    public ICollection<Movie> Movies { get; set; } = [];
}
