using RussianFlashcards.ViewModels;

namespace RussianFlashcards.Views;

public partial class WordsPage : ContentPage
{
    private readonly WordsViewModel _viewModel;

    public WordsPage(WordsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Models.Card card })
            await _viewModel.DeleteCommand.ExecuteAsync(card);
    }
}
