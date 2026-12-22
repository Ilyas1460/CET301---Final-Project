using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Views;

namespace RussianFlashcards.ViewModels;

public partial class DecksViewModel : BaseViewModel
{
    private readonly IDeckRepository _repository;

    public DecksViewModel(IDeckRepository repository)
    {
        _repository = repository;
    }

    public ObservableCollection<Deck> Decks { get; } = [];

    [ObservableProperty]
    private Deck? _selectedDeck;

    [ObservableProperty]
    private bool _isEmpty;

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        SelectedDeck = null;
        IsEmpty = false;

        var decks = await _repository.GetDecksAsync();

        Decks.Clear();
        foreach (var deck in decks)
            Decks.Add(deck);

        IsEmpty = Decks.Count == 0;
    }, "Could not load your decks.");

    partial void OnSelectedDeckChanged(Deck? value)
    {
        if (value is not null)
            _ = OpenDeckAsync(value);
    }

    private Task OpenDeckAsync(Deck deck) => RunAsync(
        () => Shell.Current.GoToAsync(nameof(CardsPage),
            new ShellNavigationQueryParameters { { "deckId", deck.Id } }),
        "Could not open the deck.");

    [RelayCommand]
    private Task AddDeckAsync() => RunAsync(
        () => Shell.Current.GoToAsync(nameof(DeckEditPage)),
        "Could not open the new deck screen.");
}
