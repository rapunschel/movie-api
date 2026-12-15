using System;
using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.DTOs.MovieDtos;

public class MovieCreateDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Title { get; set; }

    [Required(ErrorMessage = "Year is required")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Genre is required")]
    public required string Genre { get; set; }

    [Required(ErrorMessage = "Duration between 1-999")]
    [Range(1, 999)]
    public int Duration { get; set; }

    [Required(ErrorMessage = "Movie details are required")]
    public MovieDetailsCreateDto? Details { get; set; }
}
