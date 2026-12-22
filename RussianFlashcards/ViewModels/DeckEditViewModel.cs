using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;

namespace RussianFlashcards.ViewModels;

public partial class DeckEditViewModel : BaseViewModel, IQueryAttributable
{
    private readonly IDeckRepository _repository;
    private readonly IAlertService _alerts;
    private int _deckId;
    private bool _isLoaded;

    public DeckEditViewModel(IDeckRepository repository, IAlertService alerts)
    {
        _repository = repository;
        _alerts = alerts;
    }

    [ObservableProperty]
    private string _title = "New deck";

    [ObservableProperty]
    private string _name = "";

    [ObservableProperty]
    private bool _isExisting;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasValidationMessage))]
    private string _validationMessage = "";

    public bool HasValidationMessage => ValidationMessage.Length > 0;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("deckId", out var value) && value is int deckId)
            _deckId = deckId;
    }

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        if (_isLoaded) return;

        if (_deckId != 0)
        {
            var deck = await _repository.GetDeckAsync(_deckId)
                ?? throw new InvalidOperationException($"Deck {_deckId} was not found.");
            Name = deck.Name;
            Title = "Edit deck";
            IsExisting = true;
        }

        _isLoaded = true;
    }, "Could not load the deck.");

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (!_isLoaded) return;

        var deck = new Deck { Id = _deckId, Name = Name.Trim() };

        ValidationMessage = InputValidator.CheckDeck(deck, await _repository.GetDecksAsync()) ?? "";
        if (HasValidationMessage) return;

        await _repository.SaveDeckAsync(deck);
        await Shell.Current.GoToAsync("..");
    }, "Could not save the deck.");

    [RelayCommand]
    private Task DeleteAsync() => RunAsync(async () =>
    {
        var confirmed = await _alerts.ConfirmAsync(
            "Delete deck?", "The deck and all of its cards will be deleted.", "Delete");
        if (!confirmed) return;

        await _repository.DeleteDeckAsync(_deckId);

        // Go back two screens: the card list of this deck no longer exists.
        await Shell.Current.GoToAsync("../..");
    }, "Could not delete the deck.");
}
