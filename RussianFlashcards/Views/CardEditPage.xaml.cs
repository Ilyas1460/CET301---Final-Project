using RussianFlashcards.ViewModels;

namespace RussianFlashcards.Views;

public partial class CardEditPage : ContentPage
{
    private readonly CardEditViewModel _viewModel;

    public CardEditPage(CardEditViewModel viewModel)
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
