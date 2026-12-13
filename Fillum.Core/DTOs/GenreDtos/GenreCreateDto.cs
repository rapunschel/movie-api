using System;
using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.DTOs.GenreDtos;

public class GenreCreateDto
{
    [Required(ErrorMessage = "Genre name is required")]
    [StringLength(50, MinimumLength = 1)]
    public string? Name { get; set; }
}
