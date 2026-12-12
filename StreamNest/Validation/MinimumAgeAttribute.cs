using System.ComponentModel.DataAnnotations;
using StreamNest.Services;

namespace StreamNest.Validation;

/// <summary>Validates that a date of birth is not in the future and the person is at least <see cref="MinAge"/> years old.</summary>
[AttributeUsage(AttributeTargets.Property)]
public class MinimumAgeAttribute(int minAge) : ValidationAttribute
{
    public int MinAge { get; } = minAge;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        DateOnly? dob = value switch
        {
            DateTime dt => DateOnly.FromDateTime(dt),
            DateOnly d => d,
            _ => null
        };

        if (dob is null) return ValidationResult.Success; // [Required] handles empty values

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (dob > today)
            return new ValidationResult("Date of birth cannot be in the future.", [validationContext.MemberName!]);

        if (AgeHelper.CalculateAge(dob.Value, today) < MinAge)
            return new ValidationResult(ErrorMessage ?? $"You must be at least {MinAge} years old to register.",
                [validationContext.MemberName!]);

        return ValidationResult.Success;
    }
}
