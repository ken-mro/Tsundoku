using CommunityToolkit.Mvvm.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Tsundoku.ViewModels;

/// <summary>Shows a bundled legal document (docs/legal/*.html, packaged as MauiAsset "legal/...").</summary>
public partial class LegalPageViewModel : BaseViewModel
{
    private readonly string _assetPath;

    public LegalPageViewModel(string title, string assetPath)
    {
        Title = title;
        _assetPath = assetPath;
    }

    [ObservableProperty]
    WebViewSource? _source;

    /// <summary>"legal/terms.ja.html" for Japanese, "legal/terms.en.html" for every other language.</summary>
    public static string AssetPath(string document, CultureInfo culture) =>
        $"legal/{document}.{(culture.TwoLetterISOLanguageName == "ja" ? "ja" : "en")}.html";

    public async Task LoadAsync()
    {
        if (Source is not null) return;
        using var stream = await FileSystem.Current.OpenAppPackageFileAsync(_assetPath);
        using var reader = new StreamReader(stream);
        Source = new HtmlWebViewSource { Html = WithoutLanguageLink(await reader.ReadToEndAsync()) };
    }

    // The published pages link to the other language with a relative URL, which has nothing to
    // resolve against inside the app; the app already picks the language from the UI culture.
    public static string WithoutLanguageLink(string html) =>
        Regex.Replace(html, @"<p class=""lang"">.*?</p>\s*", string.Empty);
}
