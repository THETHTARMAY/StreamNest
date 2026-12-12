using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StreamNest.Data;

namespace StreamNest.Models;

// ---------------------------------------------------------------------------
// StreamNest entities. Each class below is one table in the ERD.
// ---------------------------------------------------------------------------

/// <summary>Singapore IMDA film classification, e.g. G, PG, PG13, NC16, M18, R21.</summary>
public class AgeRating
{
    public int AgeRatingId { get; set; }

    [Required, StringLength(10)]
    public string Code { get; set; } = string.Empty;          // e.g. "PG13"

    [Required, StringLength(150)]
    public string Description { get; set; } = string.Empty;

    /// <summary>Minimum viewer age needed to watch movies with this rating.</summary>
    [Range(0, 21)]
    public int MinAge { get; set; }

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

public class Genre
{
    public int GenreId { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
}

public class Country
{
    public int CountryId { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

public class Movie
{
    public int MovieId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int ReleaseYear { get; set; }

    /// <summary>Length of the movie in minutes.</summary>
    [Range(1, 600)]
    public int Duration { get; set; }

    [StringLength(500)]
    public string? CastList { get; set; }

    [StringLength(100)]
    public string? Director { get; set; }

    [StringLength(500), Url]
    public string? PosterUrl { get; set; }

    [StringLength(500), Url]
    public string? TrailerUrl { get; set; }

    [StringLength(500), Url]
    public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    [Required]
    public int AgeRatingId { get; set; }
    public AgeRating? AgeRating { get; set; }

    [Required]
    public int CountryId { get; set; }
    public Country? Country { get; set; }

    public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
    public ICollection<WatchHistory> WatchHistories { get; set; } = new List<WatchHistory>();
    public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();

    /// <summary>Average star rating (0 when there are no reviews). Not stored in the database.</summary>
    [NotMapped]
    public double AverageRating => Reviews.Count == 0 ? 0 : Math.Round(Reviews.Average(r => r.Rating), 1);
}

/// <summary>Join table: one movie can have many genres, one genre can have many movies.</summary>
public class MovieGenre
{
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    public int GenreId { get; set; }
    public Genre? Genre { get; set; }
}

public class SubscriptionPlan
{
    [Key]
    public int PlanId { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 999)]
    public decimal MonthlyPrice { get; set; }

    [Required, StringLength(10)]
    public string VideoQuality { get; set; } = string.Empty;   // 720p / 1080p / 4K

    [Range(1, 10)]
    public int MaxScreens { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }


    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
}

public class Watchlist
{
    public int WatchlistId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    public DateTime DateAdded { get; set; }
}

public class Review
{
    public int ReviewId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}

/// <summary>Stores where a viewer stopped, used for "Continue Watching".</summary>
public class WatchHistory
{
    [Key]
    public int HistoryId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    [Range(0, int.MaxValue)]
    public int LastPositionSec { get; set; }


    public DateTime LastWatchedAt { get; set; }
}

/// <summary>A movie suggested to a user, with the reason shown on screen.</summary>
public class Recommendation
{
    [Key]
    public int RecId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    [Required, StringLength(255)]
    public string Reason { get; set; } = string.Empty;          // e.g. "Because you rated a Sci-Fi movie 5 stars"

    public decimal Score { get; set; }

    public DateTime GeneratedAt { get; set; }
}
