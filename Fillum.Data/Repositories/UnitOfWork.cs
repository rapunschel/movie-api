using System.Threading.Tasks;
using Fillum.Core.DomainContracts;

namespace Fillum.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly MovieDbContext _context;

    public IMovieRepository Movies { get; }
    public IActorRepository Actors { get; }
    public IReviewRepository Reviews { get; }
    public IGenreRepository Genres { get; }


    public UnitOfWork(MovieDbContext context)
    {
        _context = context;
        Movies = new MovieRepository(context);
        Actors = new ActorRepository(context);
        Reviews = new ReviewRepository(context);
        Genres = new GenreRepository(context);
    }

    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}