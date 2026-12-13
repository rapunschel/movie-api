using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Fillum.Service.Contracts;


namespace Fillum.Services;

public class ActorService : IActorService
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ActorDto>> GetAllAsync()
    {
        var query = await _unitOfWork.Actors.GetAllAsync();
        var actors = query.Select(a => new ActorDto
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        }).ToList();

        return actors;
    }

    public async Task<ActorDto?> GetAsync(int id)
    {
        var entity = await _unitOfWork.Actors.GetAsync(id);

        if (entity == null)
        {
            return null;
        }
        var actor = new ActorDto
        {
            Id = entity.Id,
            Name = entity.Name,
            BirthYear = entity.BirthYear
        };

        return actor;
    }

    public async Task UpdateAsync(int id, ActorUpdateDto actorDto)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);
        if (actor == null)
        {
            throw new KeyNotFoundException("Actor not found.");
        }

        actor.Name = actorDto.Name;
        actor.BirthYear = actorDto.BirthYear;

        await _unitOfWork.CompleteAsync();
    }


    public async Task AddActorToMovieAsync(int movieId, int actorId)
    {
        var movie = await _unitOfWork.Movies.GetAsync(movieId, withActors: true);

        if (movie == null)
            throw new KeyNotFoundException("Movie not found.");

        var actor = await _unitOfWork.Actors.GetAsync(actorId);

        if (actor == null)
            throw new KeyNotFoundException("Actor not found.");

        if (movie.Actors.Any(a => a.Id == actorId))
            throw new InvalidOperationException("Actor is already in this movie.");

        movie.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();
    }


    public async Task<ActorDto> CreateAsync(ActorCreateDto actorDto)
    {
        var actor = new Actor
        {
            Name = actorDto.Name,
            BirthYear = actorDto.BirthYear
        };

        await _unitOfWork.Actors.AddAsync(actor);
        await _unitOfWork.CompleteAsync();

        return new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        }; ;
    }


    public async Task DeleteAsync(int id)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);

        if (actor == null)
            throw new KeyNotFoundException("Actor not found.");

        _unitOfWork.Actors.Remove(actor);
        await _unitOfWork.CompleteAsync();
    }


}
