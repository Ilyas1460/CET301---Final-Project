using CommunityToolkit.Mvvm.ComponentModel;

namespace RussianFlashcards.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    public string Greeting => "Привет!";

    public string EmptyMessage => "No decks yet.";
}
