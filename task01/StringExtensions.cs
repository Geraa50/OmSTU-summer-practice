namespace task01;

public static class StringExtensions
{
    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// Регистр символов, пробелы и знаки препинания при проверке игнорируются.
    /// </summary>
    /// <param name="input">Проверяемая строка.</param>
    /// <returns><c>true</c>, если строка — палиндром; иначе <c>false</c>.</returns>
    public static bool IsPalindrome(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        var filtered = new string(
            input.ToLowerInvariant()
                 .Where(c => !char.IsWhiteSpace(c) && !char.IsPunctuation(c))
                 .ToArray());

        var reversed = new string(filtered.Reverse().ToArray());

        return filtered == reversed;
    }
}
