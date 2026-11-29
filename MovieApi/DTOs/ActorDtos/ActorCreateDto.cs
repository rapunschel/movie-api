using System;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs;

public class ActorCreateDto
{
    public string Name { get; set; }
    public int BirthYear { get; set; }
}
