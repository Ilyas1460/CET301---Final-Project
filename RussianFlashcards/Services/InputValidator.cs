using RussianFlashcards.Models;

namespace RussianFlashcards.Services;

public static class InputValidator
{
    // Returns a message for the user, or null when the input is fine.
    public static string? CheckCard(Card card, IEnumerable<Card> existing)
    {
        if (string.IsNullOrWhiteSpace(card.Russian))
            return "Enter the Russian word.";

        if (!card.Russian.Any(letter => letter is >= '\u0400' and <= '\u04FF'))
            return "Write the Russian word in Russian (Cyrillic) letters.";

        if (string.IsNullOrWhiteSpace(card.English))
            return "Enter the English meaning.";

        if (string.IsNullOrWhiteSpace(card.Turkish))
            return "Enter the Turkish meaning.";

        if (!Categories.All.Contains(card.Category))
            return "Choose a category.";

        if (existing.Any(other => string.Equals(other.Russian.Trim(), card.Russian.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "This word is already in your list.";

        return null;
    }
}
