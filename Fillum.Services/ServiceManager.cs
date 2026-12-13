using Fillum.Core.DomainContracts;
using Fillum.Service.Contracts;

namespace Fillum.Services;

public class ServiceManager : IServiceManager
{
    // public IMovieService MovieService { get; }
    public IActorService ActorService { get; }
    // public IReviewService ReviewService { get; }
    // public IGenreService GenreService { get; }

    public ServiceManager(IUnitOfWork unitOfWork)
    {
        // MovieService = new MovieService(unitOfWork);
        ActorService = new ActorService(unitOfWork);
        // ReviewService = new ReviewService(unitOfWork);
        // GenreService = new GenreService(unitOfWork);
    }
}
