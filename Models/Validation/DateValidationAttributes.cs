using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.Models.Validation
{
    /// <summary>
    /// Ensures a student's date of birth is in the past and falls within a realistic age range (14–100 years).
    /// </summary>
    public sealed class ValidBirthDateAttribute : ValidationAttribute
    {
        private readonly int _minAge;
        private readonly int _maxAge;

        public ValidBirthDateAttribute(int minAge = 14, int maxAge = 100)
        {
            _minAge = minAge;
            _maxAge = maxAge;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if (value is not DateOnly dob)
            {
                if (value is DateTime dt)
                {
                    dob = DateOnly.FromDateTime(dt);
                }
                else
                {
                    return new ValidationResult("Please enter a valid date of birth.");
                }
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (dob >= today)
            {
                return new ValidationResult("Date of birth must be in the past.");
            }

            var age = today.Year - dob.Year;
            if (dob > today.AddYears(-age))
            {
                age--;
            }

            if (age < _minAge || age > _maxAge)
            {
                return new ValidationResult($"Student age must be between {_minAge} and {_maxAge} years.");
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Ensures a date (such as Admission Date) is not in the future.
    /// </summary>
    public sealed class NotFutureDateAttribute : ValidationAttribute
    {
        public NotFutureDateAttribute()
            : base("Date cannot be in the future.")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            DateOnly date = value switch
            {
                DateOnly d => d,
                DateTime dt => DateOnly.FromDateTime(dt),
                _ => DateOnly.MinValue
            };

            if (date == DateOnly.MinValue)
            {
                return new ValidationResult("Please enter a valid date.");
            }

            if (date > DateOnly.FromDateTime(DateTime.Today))
            {
                return new ValidationResult(ErrorMessage ?? "Date cannot be in the future.");
            }

            return ValidationResult.Success;
        }
    }
}
