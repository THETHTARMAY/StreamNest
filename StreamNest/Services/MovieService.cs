using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using StreamNest.Data;
using StreamNest.Models;

namespace StreamNest.Services;

/// <summary>Search options for the Browse page.</summary>
public record MovieFilter(string? Search = null, int? GenreId = null, int? CountryId = null, int? AgeRatingId = null);

public record DashboardStats(int Movies, int Genres, int Viewers, int ActiveSubscriptions, int Reviews);

/// <summary>Reads movie data for the pages and applies the age-rating rules.</summary>
public class MovieService(IDbContextFactory<ApplicationDbContext> dbFactory)
{
    /// <summary>
    /// The oldest age rating this person may see: their real age when logged in,
    /// or <see cref="AgeHelper.GuestMaxAge"/> for guests.
    /// </summary>
    public async Task<int> GetViewerAgeAsync(ClaimsPrincipal principal)
    {
        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return AgeHelper.GuestMaxAge;

        await using var db = await dbFactory.CreateDbContextAsync();
        var dob = await db.Users.Where(u => u.Id == userId).Select(u => (DateOnly?)u.DateOfBirth).FirstOrDefaultAsync();
        if (dob is null) return AgeHelper.GuestMaxAge;

        return AgeHelper.CalculateAge(dob.Value, DateOnly.FromDateTime(DateTime.Today));
    }

    /// <summary>Movies the viewer is old enough to see, after applying the filter.</summary>
    public async Task<List<Movie>> GetMoviesAsync(int viewerAge, MovieFilter? filter = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        IQueryable<Movie> query = db.Movies
            .AsNoTracking()
            .Include(m => m.AgeRating)
            .Include(m => m.Country)
            .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
            .Include(m => m.Reviews)
            .Where(m => m.AgeRating!.MinAge <= viewerAge);   // age-rating rule

        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var term = filter.Search.Trim();
                query = query.Where(m => m.Title.Contains(term) || (m.CastList != null && m.CastList.Contains(term)));
            }
            if (filter.GenreId is int genreId)
                query = query.Where(m => m.MovieGenres.Any(mg => mg.GenreId == genreId));
            if (filter.CountryId is int countryId)
                query = query.Where(m => m.CountryId == countryId);
            if (filter.AgeRatingId is int ratingId)
                query = query.Where(m => m.AgeRatingId == ratingId);
        }

        return await query.OrderByDescending(m => m.ReleaseYear).ThenBy(m => m.Title).ToListAsync();
    }

    /// <summary>Gets one movie with all details (no age filter, so the page can explain a restriction).</summary>
    public async Task<Movie?> GetMovieAsync(int movieId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Movies.AsNoTracking()
            .Include(m => m.AgeRating)
            .Include(m => m.Country)
            .Include(m => m.MovieGenres).ThenInclude(mg => mg.Genre)
            .Include(m => m.Reviews).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(m => m.MovieId == movieId);
    }

    public async Task<List<Genre>> GetGenresAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
    }

    /// <summary>Countries that have at least one movie (for the Browse filter).</summary>
    public async Task<List<Country>> GetCountriesWithMoviesAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Countries.AsNoTracking().Where(c => c.Movies.Any()).OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<List<AgeRating>> GetAgeRatingsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.AgeRatings.AsNoTracking().OrderBy(a => a.MinAge).ThenBy(a => a.AgeRatingId).ToListAsync();
    }

    public async Task<List<SubscriptionPlan>> GetPlansAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.SubscriptionPlans.AsNoTracking().OrderBy(p => p.MonthlyPrice).ToListAsync();
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var viewerRoleId = await db.Roles.Where(r => r.Name == DbSeeder.ViewerRole).Select(r => r.Id).FirstOrDefaultAsync();
        var viewers = await db.UserRoles.CountAsync(ur => ur.RoleId == viewerRoleId);

        return new DashboardStats(
            Movies: await db.Movies.CountAsync(),
            Genres: await db.Genres.CountAsync(),
            Viewers: viewers,
            ActiveSubscriptions: await db.Users.CountAsync(u => u.PlanId != null),
            Reviews: await db.Reviews.CountAsync());
    }
}
