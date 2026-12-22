using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;

namespace RussianFlashcards.ViewModels;

public partial class CardEditViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IDeckRepository _repository;
    private readonly IAlertService _alerts;
    private int _deckId;
    private int _cardId;
    private bool _isLoaded;

    public CardEditViewModel(IDeckRepository repository, IAlertService alerts)
    {
        _repository = repository;
        _alerts = alerts;
    }

    [ObservableProperty]
    private string _title = "New card";

    [ObservableProperty]
    private string _russian = "";

    [ObservableProperty]
    private string _meaning = "";

    [ObservableProperty]
    private string _transliteration = "";

    [ObservableProperty]
    private string _example = "";

    [ObservableProperty]
    private bool _isExisting;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasValidationMessage))]
    private string _validationMessage = "";

    public bool HasValidationMessage => ValidationMessage.Length > 0;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("deckId", out var deck) && deck is int deckId)
            _deckId = deckId;

        if (query.TryGetValue("cardId", out var card) && card is int cardId)
            _cardId = cardId;
    }

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        if (_isLoaded) return;

        if (_cardId != 0)
        {
            var card = await _repository.GetCardAsync(_cardId)
                ?? throw new InvalidOperationException($"Card {_cardId} was not found.");
            Russian = card.Russian;
            Meaning = card.Meaning;
            Transliteration = card.Transliteration;
            Example = card.Example;
            Title = "Edit card";
            IsExisting = true;
        }

        _isLoaded = true;
    }, "Could not load the card.");

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (!_isLoaded) return;

        var card = new Card
        {
            Id = _cardId,
            DeckId = _deckId,
            Russian = Russian.Trim(),
            Meaning = Meaning.Trim(),
            Transliteration = Transliteration.Trim(),
            Example = Example.Trim()
        };

        ValidationMessage = InputValidator.CheckCard(card, await _repository.GetCardsAsync(_deckId)) ?? "";
        if (HasValidationMessage) return;

        await _repository.SaveCardAsync(card);
        await Shell.Current.GoToAsync("..");
    }, "Could not save the card.");

    [RelayCommand]
    private Task DeleteAsync() => RunAsync(async () =>
    {
        var confirmed = await _alerts.ConfirmAsync(
            "Delete card?", $"\"{Russian}\" will be deleted.", "Delete");
        if (!confirmed) return;

        await _repository.DeleteCardAsync(_cardId);
        await Shell.Current.GoToAsync("..");
    }, "Could not delete the card.");
}
