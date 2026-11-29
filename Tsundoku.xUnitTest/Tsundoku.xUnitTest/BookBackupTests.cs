using Tsundoku.Models;
using Tsundoku.Repository;

namespace Tsundoku.xUnitTest;

public class BookBackupTests
{
    static readonly DateTime Registered = new(2025, 3, 1, 9, 30, 0);
    static readonly DateTime Finished = new(2025, 4, 2, 21, 5, 0);

    [Fact]
    public void RoundTrip_KeepsEveryField()
    {
        BookInfo[] books =
        [
            new() { Id = 7, Isbn10 = "4101010013", RegistrationDate = Registered, Read = false },
            new() { Id = 9, Isbn10 = "430990001X", RegistrationDate = Registered, Read = true, ReadDate = Finished },
        ];

        var restored = BookBackup.Deserialize(BookBackup.Serialize(books, Finished));

        Assert.Equal(2, restored.Count);
        Assert.Equal("4101010013", restored[0].Isbn10);
        Assert.Equal(Registered, restored[0].RegistrationDate);
        Assert.False(restored[0].Read);
        Assert.Equal(default, restored[0].ReadDate);
        Assert.Equal("430990001X", restored[1].Isbn10);
        Assert.True(restored[1].Read);
        Assert.Equal(Finished, restored[1].ReadDate);
        // Ids are assigned again by SQLite on insert.
        Assert.All(restored, b => Assert.Equal(0, b.Id));
    }

    [Fact]
    public void Serialize_WritesAppNameAndFormat()
    {
        var json = BookBackup.Serialize([], Finished);
        Assert.Contains("\"app\": \"Tsundoku\"", json);
        Assert.Contains("\"format\": 1", json);
        Assert.Empty(BookBackup.Deserialize(json));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("{\"app\":\"Other\",\"format\":1,\"books\":[]}")]
    [InlineData("{\"app\":\"Tsundoku\",\"format\":1}")]
    [InlineData("{\"app\":\"Tsundoku\",\"format\":2,\"books\":[]}")]
    [InlineData("{\"app\":\"Tsundoku\",\"format\":1,\"books\":[{\"isbn10\":\"abc\"}]}")]
    [InlineData("{\"app\":\"Tsundoku\",\"format\":1,\"books\":[null]}")]
    public void Deserialize_RejectsFilesThatAreNotBackups(string json)
    {
        Assert.Throws<InvalidBackupException>(() => BookBackup.Deserialize(json));
    }

    [Fact]
    public void Deserialize_ConvertsIsbn13AndFillsMissingReadDate()
    {
        var json = "{\"app\":\"Tsundoku\",\"format\":1,\"books\":[{\"isbn10\":\"9784101010014\",\"registrationDate\":\"2025-03-01T09:30:00\",\"read\":true}]}";
        var book = Assert.Single(BookBackup.Deserialize(json));
        Assert.Equal("4101010013", book.Isbn10);
        Assert.Equal(Registered, book.ReadDate);
    }

    [Fact]
    public void CreateFileName_UsesTimestamp()
    {
        Assert.Equal("Tsundoku-backup-20250402-210500.json", BookBackup.CreateFileName(Finished));
    }
}
