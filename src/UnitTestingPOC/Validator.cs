namespace UnitTestingPOC;

/// <summary>
/// Validation logic - demonstrates exception testing and edge cases
/// </summary>
public class Validator
{
    public void ValidateAge(int age)
    {
        if (age < 0)
            throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative");
        if (age > 150)
            throw new ArgumentOutOfRangeException(nameof(age), "Age must be realistic");
    }

    public bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return email.Contains('@') && email.Contains('.');
    }
}
