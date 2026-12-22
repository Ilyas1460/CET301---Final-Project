using SQLite;

namespace RussianFlashcards.Models;

[Table("Card")]
public class Card
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, MaxLength(30)]
    public string Category { get; set; } = "";

    [MaxLength(100)]
    public string Russian { get; set; } = "";

    [MaxLength(100)]
    public string Transliteration { get; set; } = "";

    [MaxLength(200)]
    public string English { get; set; } = "";

    [MaxLength(200)]
    public string Turkish { get; set; } = "";

    public bool IsLearned { get; set; }
}
