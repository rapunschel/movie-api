

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fillum.Core.DomainContracts;
using Fillum.Core.DTOs;
using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Data.Repositories
{

    public class ActorRepository : IActorRepository
    {

        private readonly MovieDbContext _context;

        public ActorRepository(MovieDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Actor actor)
        {
            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();

        }

        public Task<bool> AddActorToMovieAsync(int movieId, int actorId)
        {
            throw new System.NotImplementedException();
        }

        public Task<bool> AnyAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        public async Task<IEnumerable<Actor>> GetAllAsync()
        {
            var actors = await _context.Actors.ToListAsync();
            return actors;
        }

        public async Task<Actor?> GetAsync(int id)
        {
            return await _context.Actors.FindAsync(id);
        }

        public async void Remove(Actor actor)
        {
            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();

        }

        public void Update(Actor actor)
        {
            _context.Actors.Update(actor);
        }
    }
}
