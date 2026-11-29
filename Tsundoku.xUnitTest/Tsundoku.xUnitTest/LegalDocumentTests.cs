using System.Globalization;
using Tsundoku.ViewModels;

namespace Tsundoku.xUnitTest;

public class LegalDocumentTests
{
    [Theory]
    [InlineData("ja-JP", "legal/terms.ja.html")]
    [InlineData("en-US", "legal/terms.en.html")]
    [InlineData("fr-FR", "legal/terms.en.html")]
    public void AssetPath_PicksJapaneseOrEnglish(string culture, string expected)
    {
        Assert.Equal(expected, LegalPageViewModel.AssetPath("terms", new CultureInfo(culture)));
    }

    // Every document the app opens is bundled from docs/legal (MauiAsset LogicalName "legal/...").
    [Theory]
    [InlineData("terms")]
    [InlineData("privacy")]
    public void BundledDocumentsExistInBothLanguages(string document)
    {
        foreach (var lang in new[] { "ja", "en" })
        {
            var path = Path.Combine(RepositoryRoot(), "docs", "legal", $"{document}.{lang}.html");
            Assert.True(File.Exists(path), $"{path} is missing");
            var html = File.ReadAllText(path);
            Assert.Contains("<p class=\"lang\">", html);
            Assert.DoesNotContain("class=\"lang\"", LegalPageViewModel.WithoutLanguageLink(html));
        }
    }

    static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Tsundoku.csproj")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Tsundoku.csproj not found");
    }
}
