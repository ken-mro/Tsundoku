using SQLite;
using Tsundoku.Models;

namespace Tsundoku.Repository;

public class BookInfoRepository : IBookInfoRepository
{
    private string _dbPath = Constants.DataBasePath;
    private SQLiteAsyncConnection _conn = default!;
    private Task? _init;
    private readonly object _initLock = new();

    public BookInfoRepository()
    {
    }

    // The app, the first tab and the startup share-intent check all query at launch. Every caller
    // awaits the same task, so none of them runs a query before the table exists (on a fresh
    // install that showed "no such table: BookInfo").
    private Task Init()
    {
        lock (_initLock)
        {
            if (_init is null || _init.IsFaulted)
                _init = CreateConnectionAsync();
            return _init;
        }
    }

    private async Task CreateConnectionAsync()
    {
        var conn = new SQLiteAsyncConnection(_dbPath);
        await conn.CreateTableAsync<BookInfo>();
        _conn = conn;
    }

    public async Task<int> AddBookInfoAsync(string isbn10, bool isRead)
    {
        await Init();
        var dateTimeNow = DateTime.Now;

        var bookInfo = new BookInfo
        {
            RegistrationDate = dateTimeNow,
            Isbn10 = isbn10,
            Read = isRead,
            ReadDate = isRead ? dateTimeNow : default
        };

        return await _conn.InsertAsync(bookInfo);
    }

    public async Task<int> DeleteBookInfoAsync(int id)
    {
        await Init();
        return await _conn.Table<BookInfo>().Where(i => i.Id == id).DeleteAsync();
    }

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        await Init();
        var bookInfoList = await _conn.Table<BookInfo>().ToListAsync();
        return [.. bookInfoList.ConvertAll(GetBook)];
    }

    public async Task<int> GetAllBooksCountAsync()
    {
        await Init();
        return await _conn.Table<BookInfo>().CountAsync();
    }

    public async Task<int> UpdateReadStatusAsync(int Id, DateTime readDateTime, bool read)
    {
        if (Id == 0) return 0;
        await Init();
        var result = await _conn.ExecuteAsync("UPDATE BookInfo SET Read = ?, ReadDate = ? WHERE Id = ?", read, readDateTime, Id);
        return result;
    }

    public async Task<IReadOnlyList<BookInfo>> GetAllBookInfosAsync()
    {
        await Init();
        return await _conn.Table<BookInfo>().ToListAsync();
    }

    public async Task ReplaceAllBookInfosAsync(IEnumerable<BookInfo> books)
    {
        await Init();
        var rows = books.ToList();
        await _conn.RunInTransactionAsync(conn =>
        {
            conn.DeleteAll<BookInfo>();
            conn.InsertAll(rows);
        });
    }

    private Book GetBook(BookInfo bookInfo)
    {
        return new Book
        {
            Id = bookInfo.Id,
            RegistrationDate = bookInfo.RegistrationDate,
            ReadDate = bookInfo.ReadDate,
            Isbn10 = bookInfo.Isbn10,
            Read = bookInfo.Read
        };
    }
}
