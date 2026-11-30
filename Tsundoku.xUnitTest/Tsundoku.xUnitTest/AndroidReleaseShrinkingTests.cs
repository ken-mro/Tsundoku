using System.Xml.Linq;

namespace Tsundoku.xUnitTest;

/// <summary>
/// FlagsRally 1.1.20, which uses the same RevenueCat binding, crashed on launch: R8 (AndroidLinkTool=r8) removed
/// kotlinx.coroutines.android.AndroidDispatcherFactory, and RevenueCat's Purchases.configure
/// then failed with "Module with the Main dispatcher is missing". The class is only reached
/// through META-INF/services, and the .NET Android build passes neither those files nor the
/// keep rules inside the libraries' jars (META-INF/proguard) to R8; only .aar proguard.txt files.
/// So R8 may only be turned on together with our own rules that keep such classes.
/// </summary>
public class AndroidReleaseShrinkingTests
{
    // Classes the bound jars load through META-INF/services and keep with their own (ignored) rules.
    static readonly string[] ServiceLoaderClasses =
    [
        "kotlinx.coroutines.android.AndroidDispatcherFactory",
        "kotlinx.coroutines.android.AndroidExceptionPreHandler",
    ];

    [Fact]
    public void R8_IsOnlyUsedWithRulesKeepingServiceLoaderClasses()
    {
        var root = RepositoryRoot();
        var project = XDocument.Load(Path.Combine(root, "Tsundoku.csproj"));

        var usesR8 = project.Descendants()
            .Any(e => e.Name.LocalName == "AndroidLinkTool" && e.Value.Trim() == "r8");
        if (!usesR8) return;

        var rules = string.Join("\n", project.Descendants()
            .Where(e => e.Name.LocalName == "ProguardConfiguration")
            .Select(e => e.Attribute("Include")?.Value)
            .OfType<string>()
            .Select(path => File.ReadAllText(Path.Combine(root, path.Replace('\\', Path.DirectorySeparatorChar)))));

        foreach (var className in ServiceLoaderClasses)
        {
            Assert.True(rules.Contains($"-keep class {className}"),
                $"R8 is on but no ProguardConfiguration keeps {className}; the app crashes on launch without it.");
        }
    }

    // The build swaps the SDK's generated proguard_xamarin.cfg for this copy without its blanket
    // keep, so R8 can rename classes (Google Play rated obfuscation at 20% with the blanket keep).
    // The copy must still keep what the .NET runtime loads by name, or the app cannot start.
    [Theory]
    [InlineData("-keep class net.dot.jni.** { *; <init>(); }")]
    [InlineData("-keep class mono.android.** { *; <init>(...); }")]
    [InlineData("-keep class mono.MonoRuntimeProvider* { *; <init>(...); }")]
    [InlineData("-keep class net.dot.android.ApplicationRegistration { *; }")]
    [InlineData("-keep class net.dot.android.crypto.** { *; <init>(...); }")]
    public void XamarinRulesReplacement_KeepsRuntimeClasses(string rule)
    {
        Assert.Contains(rule, File.ReadAllText(XamarinRulesReplacement()));
    }

    [Fact]
    public void XamarinRulesReplacement_DoesNotKeepEveryClass()
    {
        Assert.DoesNotContain("class **", File.ReadAllText(XamarinRulesReplacement()));
    }

    static string XamarinRulesReplacement() =>
        Path.Combine(RepositoryRoot(), "Platforms", "Android", "proguard_xamarin.cfg");

    static string RepositoryRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Tsundoku.csproj")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Tsundoku.csproj not found");
    }
}
