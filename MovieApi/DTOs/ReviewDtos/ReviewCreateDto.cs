using System;

namespace MovieApi.DTOs;

public class ReviewCreateDto
{
    public string ReviwerName { get; set; }
    public string Comment { get; set; }
    public int Rating { get; set; }
}
