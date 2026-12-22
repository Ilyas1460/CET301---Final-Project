using RussianFlashcards.Models;

namespace RussianFlashcards.Data;

public interface ICardRepository
{
    Task<IReadOnlyList<Card>> GetCardsAsync();
    Task AddCardAsync(Card card);
    Task DeleteCardAsync(int id);
    Task SetLearnedAsync(int id, bool isLearned);
    Task ResetProgressAsync();
}
