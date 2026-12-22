using RussianFlashcards.Views;

namespace RussianFlashcards;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(AddWordPage), typeof(AddWordPage));
    }
}
