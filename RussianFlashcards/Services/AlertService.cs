namespace RussianFlashcards.Services;

public class AlertService : IAlertService
{
    public async Task<bool> ConfirmAsync(string title, string message, string accept)
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (page is null) return false;

        return await page.DisplayAlertAsync(title, message, accept, "Cancel");
    }
}
