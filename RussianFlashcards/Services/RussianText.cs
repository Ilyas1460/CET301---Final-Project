namespace RussianFlashcards.Services;

public static class RussianText
{
    // Russian speakers often type е instead of ё, so both are treated as the same letter.
    public static string Normalize(string text) =>
        text.Trim().Replace('ё', 'е').Replace('Ё', 'Е');

    public static bool Contains(string text, string part) =>
        Normalize(text).Contains(Normalize(part), StringComparison.OrdinalIgnoreCase);

    public static bool HasCyrillic(string text) =>
        text.Any(letter => letter is >= '\u0400' and <= '\u04FF');
}
