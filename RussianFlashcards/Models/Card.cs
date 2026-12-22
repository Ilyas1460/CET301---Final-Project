using SQLite;

namespace RussianFlashcards.Models;

[Table("Card")]
public class Card
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int DeckId { get; set; }

    [MaxLength(100)]
    public string Russian { get; set; } = "";

    [MaxLength(200)]
    public string Meaning { get; set; } = "";

    [MaxLength(100)]
    public string Transliteration { get; set; } = "";

    [MaxLength(300)]
    public string Example { get; set; } = "";
}
