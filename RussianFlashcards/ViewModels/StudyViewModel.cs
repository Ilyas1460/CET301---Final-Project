using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RussianFlashcards.Data;
using RussianFlashcards.Models;

namespace RussianFlashcards.ViewModels;

public partial class StudyViewModel : BaseViewModel
{
    private const string AllCategories = "All";

    private readonly ICardRepository _repository;
    private IReadOnlyList<Card> _cards = [];
    private List<Card> _queue = [];
    private bool _isLoaded;

    public StudyViewModel(ICardRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<string> Filters { get; } = [AllCategories, .. Categories.All];

    [ObservableProperty]
    private string _selectedFilter = AllCategories;

    [ObservableProperty]
    private Card? _currentCard;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFront))]
    private bool _isFlipped;

    [ObservableProperty]
    private bool _hasCard;

    [ObservableProperty]
    private bool _isEmpty;

    [ObservableProperty]
    private string _remainingText = "";

    [ObservableProperty]
    private string _emptyMessage = "";

    public bool IsFront => !IsFlipped;

    [RelayCommand]
    private Task LoadAsync() => RunAsync(async () =>
    {
        _cards = await _repository.GetCardsAsync();
        _isLoaded = true;
        BuildQueue();
    }, "Could not load your words.");

    partial void OnSelectedFilterChanged(string value) => BuildQueue();

    // Only words that are not learnt yet, in random order.
    private void BuildQueue()
    {
        if (!_isLoaded) return;

        var filter = SelectedFilter ?? AllCategories;
        bool InCategory(Card card) => filter == AllCategories || card.Category == filter;

        _queue = _cards
            .Where(card => !card.IsLearned && InCategory(card))
            .OrderBy(_ => Random.Shared.Next())
            .ToList();

        EmptyMessage = _cards.Any(InCategory)
            ? "You have learnt every word here. Pick another category, or reset your progress on the Progress tab."
            : "No words here yet. Add some on the Words tab.";

        ShowCurrent();
    }

    private void ShowCurrent()
    {
        IsFlipped = false;
        CurrentCard = _queue.Count > 0 ? _queue[0] : null;
        HasCard = CurrentCard is not null;
        IsEmpty = !HasCard;
        RemainingText = _queue.Count == 1 ? "1 word left to learn" : $"{_queue.Count} words left to learn";
    }

    [RelayCommand]
    private void Flip()
    {
        if (CurrentCard is not null)
            IsFlipped = !IsFlipped;
    }

    // The word goes to the back of the queue and comes round again.
    [RelayCommand]
    private void StillLearning()
    {
        if (_queue.Count == 0) return;

        var card = _queue[0];
        _queue.RemoveAt(0);
        _queue.Add(card);
        ShowCurrent();
    }

    [RelayCommand]
    private Task LearntAsync() => RunAsync(async () =>
    {
        if (CurrentCard is null) return;

        await _repository.SetLearnedAsync(CurrentCard.Id, true);
        CurrentCard.IsLearned = true;
        _queue.RemoveAt(0);
        ShowCurrent();
    }, "Could not save your progress. Try again.");
}
