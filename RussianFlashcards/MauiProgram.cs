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

        builder.Services.AddSingleton<ICardRepository>(_ =>
            new SqliteCardRepository(Path.Combine(FileSystem.AppDataDirectory, "russian.db3")));
        builder.Services.AddSingleton<IAlertService, AlertService>();

        builder.Services.AddTransient<StudyViewModel>();
        builder.Services.AddTransient<WordsViewModel>();
        builder.Services.AddTransient<AddWordViewModel>();
        builder.Services.AddTransient<ProgressViewModel>();

        builder.Services.AddTransient<StudyPage>();
        builder.Services.AddTransient<WordsPage>();
        builder.Services.AddTransient<AddWordPage>();
        builder.Services.AddTransient<ProgressPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
