using RussianFlashcards.ViewModels;

namespace RussianFlashcards.Views;

public partial class AddWordPage : ContentPage
{
    private readonly AddWordViewModel _viewModel;

    public AddWordPage(AddWordViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

}
