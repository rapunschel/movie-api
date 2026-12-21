using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.DTOs.MovieDtos;

public class MovieDetailsDto
{
    public int Id { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public required string Synopsis { get; set; }
    [Required]

    public required string Language { get; set; }
    [Required]
    public double Budget { get; set; }

    public List<ReviewDto> Reviews { get; set; } = [];
    public List<ActorDto> Actors { get; set; } = [];

}
