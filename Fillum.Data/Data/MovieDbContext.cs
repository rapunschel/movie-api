using Fillum.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fillum.Data;

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options)
        : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<MovieDetails> MovieDetails { get; set; }
    public DbSet<Genre> Genres { get; set; }

    public DbSet<Review> Reviews { get; set; }
    public DbSet<Actor> Actors { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Reviews)
            .WithOne(r => r.Movie)
            .HasForeignKey(r => r.MovieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Details)
            .WithOne(d => d.Movie)
            .HasForeignKey<MovieDetails>(d => d.MovieId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
