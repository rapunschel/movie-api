using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.DTOs.MovieDtos;

public class MovieDetailsCreateDto
{
    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public required string Synopsis { get; set; }

    [Required]
    public required string Language { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Budget must be positive.")]
    public double Budget { get; set; }
}
