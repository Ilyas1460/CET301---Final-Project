# Russian Flashcards

A .NET MAUI mobile app for learning Russian vocabulary, built as the individual project for CET 301 (Boğaziçi University, Fall 2026).

## Status

Project setup only: the app opens on a placeholder home screen.

## Planned work

1. Decks and cards, stored in SQLite
2. Study mode with spaced repetition
3. Quiz mode and progress summary

## Project structure

```
RussianFlashcards/
  Models/       decks and cards
  Data/         repository and SQLite access
  Services/     app logic, such as review scheduling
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
