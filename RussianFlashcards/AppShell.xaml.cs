using RussianFlashcards.Views;

namespace RussianFlashcards;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(CardsPage), typeof(CardsPage));
        Routing.RegisterRoute(nameof(DeckEditPage), typeof(DeckEditPage));
        Routing.RegisterRoute(nameof(CardEditPage), typeof(CardEditPage));
    }
}
