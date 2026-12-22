# Russian Flashcards

A .NET MAUI mobile app for learning Russian vocabulary, built as the individual project for CET 301 (Boğaziçi University, Fall 2026).

## Status

Decks and cards work and are saved on the device. Study and quiz modes are not built yet.

- Starter decks: alphabet, greetings, numbers and food
- Add, edit and delete your own decks and cards
- Search the cards in a deck (е also finds ё)
- Input is checked: required fields, Cyrillic letters in the Russian word, no duplicates

## Planned work

1. ~~Decks and cards, stored in SQLite~~ (done)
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
