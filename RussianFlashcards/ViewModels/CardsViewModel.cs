using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;
using RussianFlashcards.Views;

namespace RussianFlashcards.ViewModels;

public partial class CardsViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IDeckRepository _repository;
    private IReadOnlyList<Card> _allCards = [];
    private int _deckId;

    public CardsViewModel(IDeckRepository repository)
    {
        _repository = repository;
    }

    public ObservableCollection<Card> Cards { get; } = [];

    [ObservableProperty]
    private string _deckName = "Cards";

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Card? _selectedCard;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _emptyMessage = "";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("deckId", out var value) && value is int deckId)
            _deckId = deckId;
    }

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        SelectedCard = null;
        IsEmpty = false;

        var deck = await _repository.GetDeckAsync(_deckId)
            ?? throw new InvalidOperationException($"Deck {_deckId} was not found.");
        DeckName = deck.Name;

        _allCards = await _repository.GetCardsAsync(_deckId);
        ShowMatchingCards();
    }, "Could not load the cards.");

    partial void OnSearchTextChanged(string value) => ShowMatchingCards();

    private void ShowMatchingCards()
    {
        var search = SearchText ?? "";

        Cards.Clear();
        foreach (var card in _allCards)
        {
            if (RussianText.Contains(card.Russian, search)
                || RussianText.Contains(card.Meaning, search)
                || RussianText.Contains(card.Transliteration, search))
            {
                Cards.Add(card);
            }
        }

        EmptyMessage = _allCards.Count == 0
            ? "No cards yet. Add your first one."
            : "No cards match your search.";
        IsEmpty = Cards.Count == 0;
    }

    partial void OnSelectedCardChanged(Card? value)
    {
        if (value is not null)
            _ = OpenCardAsync(value.Id);
    }

    [RelayCommand]
    private Task AddCardAsync() => OpenCardAsync(0);

    private Task OpenCardAsync(int cardId) => RunAsync(
        () => Shell.Current.GoToAsync(nameof(CardEditPage),
            new ShellNavigationQueryParameters { { "deckId", _deckId }, { "cardId", cardId } }),
        "Could not open the card.");

    [RelayCommand]
    private Task EditDeckAsync() => RunAsync(
        () => Shell.Current.GoToAsync(nameof(DeckEditPage),
            new ShellNavigationQueryParameters { { "deckId", _deckId } }),
        "Could not open the deck settings.");
}
