using SQLite;

namespace RussianFlashcards.Models;

[Table("Deck")]
public class Deck
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = "";

    [Ignore]
    public int CardCount { get; set; }

    [Ignore]
    public string CardCountText => CardCount == 1 ? "1 card" : $"{CardCount} cards";
}
