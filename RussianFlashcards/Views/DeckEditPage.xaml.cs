using RussianFlashcards.ViewModels;

namespace RussianFlashcards.Views;

public partial class DeckEditPage : ContentPage
{
    private readonly DeckEditViewModel _viewModel;

    public DeckEditPage(DeckEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }
}
