namespace StreamNest.Services;

/// <summary>Business rules for age ratings. Kept separate so they can be unit tested.</summary>
public static class AgeHelper
{
    /// <summary>Guests (not logged in) only see movies rated up to this age.</summary>
    public const int GuestMaxAge = 13;

    /// <summary>Age in whole years on <paramref name="today"/>.</summary>
    public static int CalculateAge(DateOnly dateOfBirth, DateOnly today)
    {
        if (dateOfBirth > today)
            throw new ArgumentException("Date of birth cannot be in the future.", nameof(dateOfBirth));

        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age)) age--; // birthday has not happened yet this year
        return age;
    }

    /// <summary>True if a viewer of <paramref name="viewerAge"/> may watch a movie needing <paramref name="minAge"/>.</summary>
    public static bool CanWatch(int viewerAge, int minAge) => viewerAge >= minAge;
}
