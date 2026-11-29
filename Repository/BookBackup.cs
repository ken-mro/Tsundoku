using System.Text.Json;
using System.Text.Json.Serialization;
using Tsundoku.Models;
using Tsundoku.Utility;

namespace Tsundoku.Repository;

/// <summary>
/// Reads and writes the backup file: every BookInfo row as JSON. Ids are not kept, since a
/// restore replaces the table and SQLite assigns new ones.
/// </summary>
public static class BookBackup
{
    public const string AppName = "Tsundoku";
    public const int CurrentFormat = 1;
    public const string FileExtension = ".json";

    public static string CreateFileName(DateTime now) =>
        $"Tsundoku-backup-{now.ToString("yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture)}{FileExtension}";

    public static string Serialize(IEnumerable<BookInfo> books, DateTime exportedAt)
    {
        var file = new BackupFile
        {
            App = AppName,
            Format = CurrentFormat,
            ExportedAt = exportedAt,
            Books = [.. books.Select(b => new BackupBook
            {
                Isbn10 = b.Isbn10,
                RegistrationDate = b.RegistrationDate,
                Read = b.Read,
                ReadDate = b.Read ? b.ReadDate : null,
            })],
        };
        return JsonSerializer.Serialize(file, BackupJsonContext.Default.BackupFile);
    }

    /// <summary>Parses a backup file. Throws <see cref="InvalidBackupException"/> when it is not one.</summary>
    public static IReadOnlyList<BookInfo> Deserialize(string json)
    {
        BackupFile? file;
        try
        {
            file = JsonSerializer.Deserialize(json, BackupJsonContext.Default.BackupFile);
        }
        catch (JsonException ex)
        {
            throw new InvalidBackupException("The file is not valid JSON.", ex);
        }

        if (file is null || file.App != AppName || file.Books is null)
            throw new InvalidBackupException("The file is not a Tsundoku backup.");
        if (file.Format > CurrentFormat)
            throw new InvalidBackupException($"Backup format {file.Format} is newer than this app supports.");

        var books = new List<BookInfo>(file.Books.Count);
        foreach (var b in file.Books)
        {
            if (b is null || !IsbnUtility.IsIsbnCode(b.Isbn10 ?? string.Empty))
                throw new InvalidBackupException($"Invalid ISBN in the backup: {b?.Isbn10}");
            books.Add(new BookInfo
            {
                Isbn10 = IsbnUtility.GetIsbn10(b.Isbn10!),
                RegistrationDate = b.RegistrationDate,
                Read = b.Read,
                ReadDate = b.Read ? b.ReadDate ?? b.RegistrationDate : default,
            });
        }
        return books;
    }
}

public class InvalidBackupException : Exception
{
    public InvalidBackupException(string message, Exception? inner = null) : base(message, inner) { }
}

public class BackupFile
{
    public string? App { get; set; }
    public int Format { get; set; }
    public DateTime ExportedAt { get; set; }
    public List<BackupBook?>? Books { get; set; }
}

public class BackupBook
{
    public string? Isbn10 { get; set; }
    public DateTime RegistrationDate { get; set; }
    public bool Read { get; set; }
    public DateTime? ReadDate { get; set; }
}

// Source-generated so the backup keeps working when the Release build trims reflection metadata.
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true)]
[JsonSerializable(typeof(BackupFile))]
internal partial class BackupJsonContext : JsonSerializerContext
{
}
