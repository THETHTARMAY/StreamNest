using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StreamNest.Models;

namespace StreamNest.Data;

// REPLACES the template's Data/ApplicationDbContext.cs
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<AgeRating> AgeRatings => Set<AgeRating>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<MovieGenre> MovieGenres => Set<MovieGenre>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<WatchHistory> WatchHistories => Set<WatchHistory>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // keep: creates the Identity tables

        // ---------- keys, unique rules and relationships ----------
        builder.Entity<MovieGenre>().HasKey(mg => new { mg.MovieId, mg.GenreId });

        builder.Entity<AgeRating>().HasIndex(a => a.Code).IsUnique();
        builder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();
        builder.Entity<Country>().HasIndex(c => c.Name).IsUnique();

        // A user can only add a movie to the watchlist once, review it once, and has one history row per movie.
        builder.Entity<Watchlist>().HasIndex(w => new { w.UserId, w.MovieId }).IsUnique();
        builder.Entity<Review>().HasIndex(r => new { r.UserId, r.MovieId }).IsUnique();
        builder.Entity<WatchHistory>().HasIndex(h => new { h.UserId, h.MovieId }).IsUnique();

        builder.Entity<SubscriptionPlan>().Property(p => p.MonthlyPrice).HasPrecision(6, 2);
        builder.Entity<Recommendation>().Property(r => r.Score).HasPrecision(5, 2);

        // Deleting a plan does not delete users; their plan becomes empty.
        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Plan).WithMany(p => p.Users)
            .HasForeignKey(u => u.PlanId).OnDelete(DeleteBehavior.SetNull);

        // An age rating that is still used by movies cannot be deleted.
        builder.Entity<Movie>()
            .HasOne(m => m.AgeRating).WithMany(a => a.Movies)
            .HasForeignKey(m => m.AgeRatingId).OnDelete(DeleteBehavior.Restrict);

        // A country that is still used by movies cannot be deleted.
        builder.Entity<Movie>()
            .HasOne(m => m.Country).WithMany(c => c.Movies)
            .HasForeignKey(m => m.CountryId).OnDelete(DeleteBehavior.Restrict);

        SeedData(builder);
    }

    // ---------- starting data (inserted by the migration) ----------
    private static void SeedData(ModelBuilder b)
    {
        b.Entity<AgeRating>().HasData(
            new AgeRating { AgeRatingId = 1, Code = "G", MinAge = 0, Description = "General – suitable for all ages" },
            new AgeRating { AgeRatingId = 2, Code = "PG", MinAge = 0, Description = "Parental Guidance – suitable for all, but parents should guide young children" },
            new AgeRating { AgeRatingId = 3, Code = "PG13", MinAge = 13, Description = "Parental Guidance 13 – suitable for persons aged 13 and above" },
            new AgeRating { AgeRatingId = 4, Code = "NC16", MinAge = 16, Description = "No Children under 16" },
            new AgeRating { AgeRatingId = 5, Code = "M18", MinAge = 18, Description = "Mature 18 – for persons aged 18 and above" },
            new AgeRating { AgeRatingId = 6, Code = "R21", MinAge = 21, Description = "Restricted 21 – for persons aged 21 and above" });

        b.Entity<Genre>().HasData(
            new Genre { GenreId = 1, Name = "Action" },
            new Genre { GenreId = 2, Name = "Comedy" },
            new Genre { GenreId = 3, Name = "Drama" },
            new Genre { GenreId = 4, Name = "Sci-Fi" },
            new Genre { GenreId = 5, Name = "Horror" },
            new Genre { GenreId = 6, Name = "Romance" },
            new Genre { GenreId = 7, Name = "Animation" },
            new Genre { GenreId = 8, Name = "Thriller" });

        b.Entity<SubscriptionPlan>().HasData(
            new SubscriptionPlan { PlanId = 1, Name = "Basic", MonthlyPrice = 8.98m, VideoQuality = "720p", MaxScreens = 1, Description = "Watch on 1 screen in HD." },
            new SubscriptionPlan { PlanId = 2, Name = "Standard", MonthlyPrice = 13.98m, VideoQuality = "1080p", MaxScreens = 2, Description = "Watch on 2 screens in Full HD." },
            new SubscriptionPlan { PlanId = 3, Name = "Premium", MonthlyPrice = 18.98m, VideoQuality = "4K", MaxScreens = 4, Description = "Watch on 4 screens in Ultra HD." });

        b.Entity<Country>().HasData(
            new Country { CountryId = 1, Name = "Singapore" },
            new Country { CountryId = 2, Name = "United States" },
            new Country { CountryId = 3, Name = "United Kingdom" },
            new Country { CountryId = 4, Name = "South Korea" },
            new Country { CountryId = 5, Name = "Japan" },
            new Country { CountryId = 6, Name = "China" },
            new Country { CountryId = 7, Name = "India" },
            new Country { CountryId = 8, Name = "Thailand" },
            new Country { CountryId = 9, Name = "France" });

        var created = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc);
        b.Entity<Movie>().HasData(
            new Movie { MovieId = 1, CountryId = 2, Title = "Orbit Drift", ReleaseYear = 2025, Duration = 128, AgeRatingId = 3, CreatedAt = created,
                Description = "A stranded engineer must repair a drifting space station before its orbit decays.", Director = "Lena Ward", CastList = "Sam Rivera, Mia Chen, Omar Haddad" },
            new Movie { MovieId = 2, CountryId = 1, Title = "Midnight Harbor", ReleaseYear = 2024, Duration = 112, AgeRatingId = 4, CreatedAt = created,
                Description = "A dock worker uncovers a smuggling ring hidden inside a quiet harbour town.", Director = "Victor Lim", CastList = "Daniel Ong, Priya Nair" },
            new Movie { MovieId = 3, CountryId = 1, Title = "Paper Lanterns", ReleaseYear = 2023, Duration = 104, AgeRatingId = 2, CreatedAt = created,
                Description = "Three generations of a family reunite to save their lantern shop.", Director = "Grace Tan", CastList = "Alice Goh, Henry Toh" },
            new Movie { MovieId = 4, CountryId = 2, Title = "Iron Meadow", ReleaseYear = 2025, Duration = 121, AgeRatingId = 4, CreatedAt = created,
                Description = "A retired soldier defends her farming village from a private army.", Director = "Marcus Bell", CastList = "Rina Sato, Leo Park" },
            new Movie { MovieId = 5, CountryId = 3, Title = "Byte Club", ReleaseYear = 2024, Duration = 96, AgeRatingId = 1, CreatedAt = created,
                Description = "A group of students accidentally turn their school robot into a stand-up comedian.", Director = "Nora Quinn", CastList = "Ethan Yeo, Zara Lee" },
            new Movie { MovieId = 6, CountryId = 3, Title = "Glass Valley", ReleaseYear = 2021, Duration = 118, AgeRatingId = 5, CreatedAt = created,
                Description = "A detective returns to her hometown to solve a decades-old disappearance.", Director = "Hugo Brandt", CastList = "Clara Moss, Ivan Petrov" },
            new Movie { MovieId = 7, CountryId = 4, Title = "The Quiet Shore", ReleaseYear = 2022, Duration = 101, AgeRatingId = 3, CreatedAt = created,
                Description = "Two strangers keep meeting at the same beach every summer.", Director = "Isla Grant", CastList = "Noah Tan, Emma Koh" },
            new Movie { MovieId = 8, CountryId = 5, Title = "Night Ward", ReleaseYear = 2023, Duration = 99, AgeRatingId = 6, CreatedAt = created,
                Description = "Night-shift nurses fight to survive in a hospital that seems to be alive.", Director = "Felix Crane", CastList = "Maya Holt, Ben Cruz" },
            new Movie { MovieId = 9, CountryId = 5, Title = "Sky Pup", ReleaseYear = 2025, Duration = 88, AgeRatingId = 1, CreatedAt = created,
                Description = "An animated puppy learns to fly to rescue her friends from a storm.", Director = "Oliver Park", CastList = "Voice cast" },
            new Movie { MovieId = 10, CountryId = 2, Title = "Last Frontier", ReleaseYear = 2023, Duration = 134, AgeRatingId = 3, CreatedAt = created,
                Description = "Colonists on a distant planet discover they are not alone.", Director = "Lena Ward", CastList = "Sam Rivera, Kai Murata" });

        b.Entity<MovieGenre>().HasData(
            new MovieGenre { MovieId = 1, GenreId = 4 }, new MovieGenre { MovieId = 1, GenreId = 1 },
            new MovieGenre { MovieId = 2, GenreId = 8 },
            new MovieGenre { MovieId = 3, GenreId = 3 },
            new MovieGenre { MovieId = 4, GenreId = 1 }, new MovieGenre { MovieId = 4, GenreId = 3 },
            new MovieGenre { MovieId = 5, GenreId = 2 },
            new MovieGenre { MovieId = 6, GenreId = 8 }, new MovieGenre { MovieId = 6, GenreId = 3 },
            new MovieGenre { MovieId = 7, GenreId = 6 }, new MovieGenre { MovieId = 7, GenreId = 3 },
            new MovieGenre { MovieId = 8, GenreId = 5 },
            new MovieGenre { MovieId = 9, GenreId = 7 }, new MovieGenre { MovieId = 9, GenreId = 2 },
            new MovieGenre { MovieId = 10, GenreId = 4 });
    }
}
