using Microsoft.Extensions.Logging;
using RussianFlashcards.Data;
using RussianFlashcards.Services;
using RussianFlashcards.ViewModels;
using RussianFlashcards.Views;

namespace RussianFlashcards;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<IDeckRepository>(_ =>
            new SqliteDeckRepository(Path.Combine(FileSystem.AppDataDirectory, "flashcards.db3")));
        builder.Services.AddSingleton<IAlertService, AlertService>();

        builder.Services.AddTransient<DecksViewModel>();
        builder.Services.AddTransient<CardsViewModel>();
        builder.Services.AddTransient<DeckEditViewModel>();
        builder.Services.AddTransient<CardEditViewModel>();

        builder.Services.AddTransient<DecksPage>();
        builder.Services.AddTransient<CardsPage>();
        builder.Services.AddTransient<DeckEditPage>();
        builder.Services.AddTransient<CardEditPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
