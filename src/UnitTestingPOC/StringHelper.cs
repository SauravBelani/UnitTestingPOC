namespace UnitTestingPOC;

/// <summary>
/// String utility methods - demonstrates parameterized tests and edge cases
/// </summary>
public static class StringHelper
{
    public static bool IsPalindrome(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        var cleaned = new string(input.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        return cleaned == new string(cleaned.Reverse().ToArray());
    }

    public static string Reverse(string input) => input == null ? string.Empty : new string(input.Reverse().ToArray());

    public static int WordCount(string input) => string.IsNullOrWhiteSpace(input) ? 0 : input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}
