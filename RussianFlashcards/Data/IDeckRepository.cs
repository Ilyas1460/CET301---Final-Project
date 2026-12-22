using RussianFlashcards.Models;

namespace RussianFlashcards.Data;

public interface IDeckRepository
{
    Task<IReadOnlyList<Deck>> GetDecksAsync();
    Task<Deck?> GetDeckAsync(int id);
    Task SaveDeckAsync(Deck deck);
    Task DeleteDeckAsync(int id);

    Task<IReadOnlyList<Card>> GetCardsAsync(int deckId);
    Task<Card?> GetCardAsync(int id);
    Task SaveCardAsync(Card card);
    Task DeleteCardAsync(int id);
}
