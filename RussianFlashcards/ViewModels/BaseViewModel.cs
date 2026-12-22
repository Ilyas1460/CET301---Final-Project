using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RussianFlashcards.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = "";

    public bool HasError => ErrorMessage.Length > 0;

    protected async Task RunAsync(Func<Task> action, string errorMessage)
    {
        if (IsBusy) return;

        IsBusy = true;
        ErrorMessage = "";
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = errorMessage;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
