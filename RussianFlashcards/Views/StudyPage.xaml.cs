using RussianFlashcards.ViewModels;

namespace RussianFlashcards.Views;

public partial class StudyPage : ContentPage
{
    private readonly StudyViewModel _viewModel;

    public StudyPage(StudyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    // A new card pops in: it starts a little smaller and grows to full size.
    private async void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(StudyViewModel.CurrentCard) || _viewModel.CurrentCard is null)
            return;

        try
        {
            CardView.Scale = 0.9;
            await CardView.ScaleToAsync(1, 180, Easing.CubicOut);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            CardView.Scale = 1;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    private bool _isTurning;

    // Turns the card: it spins edge-on, swaps sides, and spins back.
    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (_isTurning) return;

        _isTurning = true;
        try
        {
            await CardView.RotateYToAsync(90, 120);
            _viewModel.FlipCommand.Execute(null);
            CardView.RotationY = -90;
            await CardView.RotateYToAsync(0, 120);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            CardView.RotationY = 0;
        }
        finally
        {
            _isTurning = false;
        }
    }
}
