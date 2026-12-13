using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.DTOs.MovieDtos;

public class MovieDetailsCreateDto
{
    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public required string Synopsis { get; set; }

    [Required]
    public required string Language { get; set; }

    [Required]
    public double Budget { get; set; }
}