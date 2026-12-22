namespace RussianFlashcards.Services;

public interface IAlertService
{
    Task<bool> ConfirmAsync(string title, string message, string accept);
}
