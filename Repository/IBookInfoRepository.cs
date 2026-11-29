using Tsundoku.Models;

namespace Tsundoku.Repository;

public interface IBookInfoRepository
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<int> GetAllBooksCountAsync();
    Task<int> AddBookInfoAsync(string isbn10, bool isRead);
    Task<int> DeleteBookInfoAsync(int id);
    Task<int> UpdateReadStatusAsync(int Id, DateTime readDateTime, bool read);
    Task<IReadOnlyList<BookInfo>> GetAllBookInfosAsync();
    /// <summary>Deletes every book and inserts <paramref name="books"/> in one transaction.</summary>
    Task ReplaceAllBookInfosAsync(IEnumerable<BookInfo> books);
}
