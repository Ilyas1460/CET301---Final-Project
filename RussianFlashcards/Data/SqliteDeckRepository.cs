using RussianFlashcards.Models;
using SQLite;

namespace RussianFlashcards.Data;

public class SqliteDeckRepository : IDeckRepository
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteDeckRepository(string databasePath)
    {
        _databasePath = databasePath;
    }

    private async Task<SQLiteAsyncConnection> ConnectAsync()
    {
        if (_connection is not null) return _connection;
        await _gate.WaitAsync();
        try
        {
            if (_connection is not null) return _connection;
            var connection = new SQLiteAsyncConnection(_databasePath, Flags);
            await connection.CreateTableAsync<Deck>();
            await connection.CreateTableAsync<Card>();
            await connection.RunInTransactionAsync(AddStarterDecks);
            _connection = connection;
            return _connection;
        }
        finally { _gate.Release(); }
    }

    // user_version is a number SQLite keeps inside the database file. It is 0 in a new file,
    // so the starter decks are added only once, even if the user later deletes them.
    private static void AddStarterDecks(SQLiteConnection db)
    {
        if (db.ExecuteScalar<int>("PRAGMA user_version") != 0) return;

        foreach (var (name, cards) in StarterDecks.Create())
        {
            var deck = new Deck { Name = name };
            db.Insert(deck);

            foreach (var card in cards)
            {
                card.DeckId = deck.Id;
                db.Insert(card);
            }
        }

        db.Execute("PRAGMA user_version = 1");
    }

    public async Task<IReadOnlyList<Deck>> GetDecksAsync()
    {
        var db = await ConnectAsync();
        var decks = await db.Table<Deck>().OrderBy(d => d.Id).ToListAsync();
        var cards = await db.Table<Card>().ToListAsync();

        foreach (var deck in decks)
            deck.CardCount = cards.Count(c => c.DeckId == deck.Id);

        return decks;
    }

    public async Task<Deck?> GetDeckAsync(int id)
    {
        var db = await ConnectAsync();
        return await db.FindAsync<Deck>(id);
    }

    public async Task SaveDeckAsync(Deck deck)
    {
        var db = await ConnectAsync();

        if (deck.Id == 0)
            await db.InsertAsync(deck);
        else
            await db.UpdateAsync(deck);
    }

    public async Task DeleteDeckAsync(int id)
    {
        var db = await ConnectAsync();

        await db.RunInTransactionAsync(connection =>
        {
            connection.Execute("DELETE FROM Card WHERE DeckId = ?", id);
            connection.Delete<Deck>(id);
        });
    }

    public async Task<IReadOnlyList<Card>> GetCardsAsync(int deckId)
    {
        var db = await ConnectAsync();
        return await db.Table<Card>()
                       .Where(c => c.DeckId == deckId)
                       .OrderBy(c => c.Id)
                       .ToListAsync();
    }

    public async Task<Card?> GetCardAsync(int id)
    {
        var db = await ConnectAsync();
        return await db.FindAsync<Card>(id);
    }

    public async Task SaveCardAsync(Card card)
    {
        var db = await ConnectAsync();

        if (card.Id == 0)
            await db.InsertAsync(card);
        else
            await db.UpdateAsync(card);
    }

    public async Task DeleteCardAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Card>(id);
    }
}
