using RussianFlashcards.Models;
using SQLite;

namespace RussianFlashcards.Data;

public class SqliteCardRepository : ICardRepository
{
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly string _databasePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SQLiteAsyncConnection? _connection;

    public SqliteCardRepository(string databasePath)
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
            await connection.CreateTableAsync<Card>();
            await connection.RunInTransactionAsync(AddStarterWords);
            _connection = connection;
            return _connection;
        }
        finally { _gate.Release(); }
    }

    // user_version is a number SQLite keeps inside the database file. It is 0 in a new file,
    // so the starter words are added only once, even if the user later deletes them all.
    private static void AddStarterWords(SQLiteConnection db)
    {
        if (db.ExecuteScalar<int>("PRAGMA user_version") != 0) return;

        foreach (var card in StarterWords.Create())
            db.Insert(card);

        db.Execute("PRAGMA user_version = 1");
    }

    public async Task<IReadOnlyList<Card>> GetCardsAsync()
    {
        var db = await ConnectAsync();
        return await db.Table<Card>().OrderBy(c => c.Id).ToListAsync();
    }

    public async Task AddCardAsync(Card card)
    {
        var db = await ConnectAsync();
        await db.InsertAsync(card);
    }

    public async Task DeleteCardAsync(int id)
    {
        var db = await ConnectAsync();
        await db.DeleteAsync<Card>(id);
    }

    public async Task SetLearnedAsync(int id, bool isLearned)
    {
        var db = await ConnectAsync();
        await db.ExecuteAsync("UPDATE Card SET IsLearned = ? WHERE Id = ?", isLearned, id);
    }

    public async Task ResetProgressAsync()
    {
        var db = await ConnectAsync();
        await db.ExecuteAsync("UPDATE Card SET IsLearned = 0");
    }
}
