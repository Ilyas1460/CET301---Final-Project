using RussianFlashcards.Models;

namespace RussianFlashcards.Services;

public static class InputValidator
{
    public static string? CheckDeck(Deck deck, IEnumerable<Deck> existing)
    {
        if (string.IsNullOrWhiteSpace(deck.Name))
            return "Enter a deck name.";

        if (existing.Any(other => other.Id != deck.Id && IsSameText(other.Name, deck.Name)))
            return "You already have a deck with this name.";

        return null;
    }

    public static string? CheckCard(Card card, IEnumerable<Card> cardsInDeck)
    {
        if (string.IsNullOrWhiteSpace(card.Russian))
            return "Enter the Russian word.";

        if (!RussianText.HasCyrillic(card.Russian))
            return "Write the Russian word in Russian (Cyrillic) letters.";

        if (string.IsNullOrWhiteSpace(card.Meaning))
            return "Enter the meaning.";

        if (cardsInDeck.Any(other => other.Id != card.Id && IsSameText(other.Russian, card.Russian)))
            return "This word is already in the deck.";

        return null;
    }

    // Ignores capitals and outer spaces. Unlike search, е and ё stay different here,
    // because they are separate letters (все and всё are two words).
    private static bool IsSameText(string first, string second) =>
        string.Equals(first.Trim(), second.Trim(), StringComparison.OrdinalIgnoreCase);
}
