using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;
using RussianFlashcards.Views;

namespace RussianFlashcards.ViewModels;

public partial class WordsViewModel : BaseViewModel
{
    private readonly ICardRepository _repository;
    private readonly IAlertService _alerts;

    public WordsViewModel(ICardRepository repository, IAlertService alerts)
    {
        _repository = repository;
        _alerts = alerts;
    }

    public ObservableCollection<CardGroup> Groups { get; } = [];

    [ObservableProperty]
    private bool _isEmpty;

    [RelayCommand]
    private Task LoadAsync() => RunAsync(LoadCardsAsync, "Could not load your words.");

    private async Task LoadCardsAsync()
    {
        var cards = await _repository.GetCardsAsync();

        Groups.Clear();
        foreach (var category in Categories.All)
        {
            var inCategory = cards.Where(card => card.Category == category).ToList();
            if (inCategory.Count > 0)
                Groups.Add(new CardGroup(category, inCategory));
        }

        IsEmpty = Groups.Count == 0;
    }

    [RelayCommand]
    private Task AddWordAsync() => RunAsync(
        () => Shell.Current.GoToAsync(nameof(AddWordPage)),
        "Could not open the new word screen.");

    [RelayCommand]
    private Task DeleteAsync(Card card) => RunAsync(async () =>
    {
        var confirmed = await _alerts.ConfirmAsync(
            "Delete word?", $"\"{card.Russian}\" will be deleted.", "Delete");
        if (!confirmed) return;

        await _repository.DeleteCardAsync(card.Id);
        await LoadCardsAsync();
    }, "Could not delete the word.");
}
