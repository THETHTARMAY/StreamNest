using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using StreamNest.Models;

namespace StreamNest.Data;

// REPLACES the template's Data/ApplicationUser.cs
// Extra profile data for each StreamNest user (Identity already stores email, password hash, etc.).
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Used to work out the user's age for age-rating checks.</summary>
    public DateOnly DateOfBirth { get; set; }

    public int? PlanId { get; set; }
    public SubscriptionPlan? Plan { get; set; }

    public DateTime? SubscriptionStart { get; set; }

    /// <summary>When the user registered. Set automatically.</summary>
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<Watchlist> Watchlists { get; set; } = new List<Watchlist>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<WatchHistory> WatchHistories { get; set; } = new List<WatchHistory>();
    public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}
