using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;
using RussianFlashcards.Services;

namespace RussianFlashcards.ViewModels;

public partial class AddWordViewModel : BaseViewModel
{
    private readonly ICardRepository _repository;

    public AddWordViewModel(ICardRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<string> CategoryOptions => Categories.All;

    [ObservableProperty]
    private string _russian = "";

    [ObservableProperty]
    private string _transliteration = "";

    [ObservableProperty]
    private string _english = "";

    [ObservableProperty]
    private string _turkish = "";

    [ObservableProperty]
    private string _category = Categories.All[0];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasValidationMessage))]
    private string _validationMessage = "";

    public bool HasValidationMessage => ValidationMessage.Length > 0;

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        var card = new Card
        {
            Category = Category ?? "",
            Russian = Russian.Trim(),
            Transliteration = Transliteration.Trim(),
            English = English.Trim(),
            Turkish = Turkish.Trim()
        };

        ValidationMessage = InputValidator.CheckCard(card, await _repository.GetCardsAsync()) ?? "";
        if (HasValidationMessage) return;

        await _repository.AddCardAsync(card);
        await Shell.Current.GoToAsync("..");
    }, "Could not save the word.");
}
