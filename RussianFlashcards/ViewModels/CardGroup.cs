using RussianFlashcards.Models;

namespace RussianFlashcards.ViewModels;

public class CardGroup(string category, List<Card> cards) : List<Card>(cards)
{
    public string Category { get; } = category;

    public string Title => $"{Category} ({Count})";
}
