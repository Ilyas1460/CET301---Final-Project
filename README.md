# Russian Flashcards

A .NET MAUI mobile app for learning Russian words, with English and Turkish meanings. Built as the individual project for CET 301 (Boğaziçi University, Fall 2026).

## Features

- **Flashcards:** a card shows a Russian word; tap it and it turns to show the English and Turkish meaning; tap again to turn it back. Mark each word "I learnt it" or "Still learning". Pick one category or all of them.
- **Words:** all words, grouped into five categories (Greetings, Numbers, Food, Animals, Colours). Add your own words and delete ones you don't want.
- **Progress:** how many words are learnt in each category, and a button to reset.
- 55 starter words. Everything is saved on the device in SQLite.
- Works in light and dark mode.

## Project structure

```
RussianFlashcards/
  Models/       Card and the list of categories
  Data/         repository interface, SQLite version, starter words
  Services/     input checks, alert dialogs
  ViewModels/   screen state and commands (CommunityToolkit.Mvvm)
  Views/        XAML pages
  Resources/    fonts, icons, colours and styles
  Platforms/    startup code for each platform
```

## Requirements

- .NET 10 SDK
- .NET MAUI workload: `dotnet workload install maui`
- For Android: the Android SDK, a JDK, and an emulator or a phone with USB debugging

## Running

From the `RussianFlashcards` folder:

```
dotnet build -f net10.0-android -t:Run
```

For a quick check in a Windows desktop window:

```
dotnet run -f net10.0-windows10.0.19041.0
```

See `AI-USAGE.md` for how AI tools were used.
