using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;

namespace RussianFlashcards.ViewModels;

public partial class ProgressViewModel : BaseViewModel
{
    private readonly ICardRepository _repository;
    private readonly IAlertService _alerts;

    public ProgressViewModel(ICardRepository repository, IAlertService alerts)
    {
        _repository = repository;
        _alerts = alerts;
    }

    public ObservableCollection<CategoryProgress> Items { get; } = [];

    [ObservableProperty]
    private string _overallText = "";

    [ObservableProperty]
    private double _overallFraction;

    [ObservableProperty]
    private bool _isEmpty;

    [RelayCommand]
    private Task LoadAsync() => RunAsync(LoadCardsAsync, "Could not load your progress.");

    private async Task LoadCardsAsync()
    {
        var cards = await _repository.GetCardsAsync();

        Items.Clear();
        foreach (var category in Categories.All)
        {
            var inCategory = cards.Where(card => card.Category == category).ToList();
            Items.Add(new CategoryProgress(category, inCategory.Count(card => card.IsLearned), inCategory.Count));
        }

        var learned = cards.Count(card => card.IsLearned);
        OverallText = $"{learned} of {cards.Count} words learnt";
        OverallFraction = cards.Count == 0 ? 0 : (double)learned / cards.Count;
        IsEmpty = cards.Count == 0;
    }

    [RelayCommand]
    private Task ResetAsync() => RunAsync(async () =>
    {
        var confirmed = await _alerts.ConfirmAsync(
            "Reset progress?", "All words will be marked as not learnt.", "Reset");
        if (!confirmed) return;

        await _repository.ResetProgressAsync();
        await LoadCardsAsync();
    }, "Could not reset your progress.");
}
