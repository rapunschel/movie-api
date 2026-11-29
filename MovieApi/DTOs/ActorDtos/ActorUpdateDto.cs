using System;
using System.ComponentModel.DataAnnotations;

namespace MovieApi.DTOs;

public class ActorUpdateDto
{
    public string Name { get; set; }
    public int BirthYear { get; set; }
}
