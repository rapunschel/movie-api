using System;
using System.ComponentModel.DataAnnotations;

namespace Fillum.Core.Entities;

public class Review
{
    public int Id { get; set; }
    public string ReviwerName { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }

    public Movie? movie { get; set; }
}
