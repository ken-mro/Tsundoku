using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Text;
using Tsundoku.Repository;
using Tsundoku.Resources;
using Tsundoku.Views;

namespace Tsundoku.ViewModels;

public partial class SettingsPageViewModel : BaseViewModel
{
    private readonly IBookInfoRepository _bookInfoRepository;

    public SettingsPageViewModel(IBookInfoRepository bookInfoRepository)
    {
        _bookInfoRepository = bookInfoRepository;
    }

    public string VersionString
    {
        get
        {
            try
            {
                return string.Format(AppResources.VersionFormat, AppInfo.Current.VersionString);
            }
            catch (NotImplementedException)
            {
                // The platform-neutral net10.0 head (tests, smoke check) has no AppInfo.
                return string.Empty;
            }
        }
    }

    [RelayCommand]
    async Task BackupAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var books = await _bookInfoRepository.GetAllBookInfosAsync();
            if (books.Count == 0)
            {
                await Shell.Current.CurrentPage.DisplayAlertAsync(AppResources.Backup, AppResources.NoBooksToBackUp, "OK");
                return;
            }

            // The system "save as" dialog lets the user pick the device (Downloads), Google Drive,
            // iCloud Drive or any other document provider.
            var now = DateTime.Now;
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(BookBackup.Serialize(books, now)));
            var result = await FileSaver.Default.SaveAsync(BookBackup.CreateFileName(now), stream, CancellationToken.None);
            if (result.IsCancelled) return;
            result.EnsureSuccess();

            await Shell.Current.CurrentPage.DisplayAlertAsync(
                AppResources.Completed,
                string.Format(CultureInfo.CurrentCulture, AppResources.BackupSaved, books.Count),
                "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.CurrentPage.DisplayAlertAsync(AppResources.Error, ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Cloud providers often report .json files as octet-stream or plain text, so those are offered too.
    static readonly FilePickerFileType BackupFileTypes = new(new Dictionary<DevicePlatform, IEnumerable<string>>
    {
        { DevicePlatform.Android, ["application/json", "application/octet-stream", "text/plain"] },
        { DevicePlatform.iOS, ["public.json", "public.plain-text"] },
        { DevicePlatform.MacCatalyst, ["public.json", "public.plain-text"] },
        { DevicePlatform.WinUI, [BookBackup.FileExtension] },
    });

    [RelayCommand]
    async Task RestoreAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var picked = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = AppResources.Restore,
                FileTypes = BackupFileTypes,
            });
            if (picked is null) return;

            IReadOnlyList<Models.BookInfo> books;
            try
            {
                using var stream = await picked.OpenReadAsync();
                using var reader = new StreamReader(stream);
                books = BookBackup.Deserialize(await reader.ReadToEndAsync());
            }
            catch (InvalidBackupException)
            {
                await Shell.Current.CurrentPage.DisplayAlertAsync(AppResources.Error, AppResources.InvalidBackupFile, "OK");
                return;
            }

            var currentCount = await _bookInfoRepository.GetAllBooksCountAsync();
            var proceeds = await Shell.Current.CurrentPage.DisplayAlertAsync(
                AppResources.Confirmation,
                string.Format(CultureInfo.CurrentCulture, AppResources.RestoreConfirm, currentCount, books.Count),
                AppResources.Restore,
                AppResources.No);
            if (!proceeds) return;

            await _bookInfoRepository.ReplaceAllBookInfosAsync(books);
            await Shell.Current.CurrentPage.DisplayAlertAsync(
                AppResources.Completed,
                string.Format(CultureInfo.CurrentCulture, AppResources.RestoreCompleted, books.Count),
                "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.CurrentPage.DisplayAlertAsync(AppResources.Error, ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    Task OpenTermsAsync() => OpenLegalAsync(AppResources.TermsOfService, "terms");

    [RelayCommand]
    Task OpenPrivacyPolicyAsync() => OpenLegalAsync(AppResources.PrivacyPolicy, "privacy");

    static async Task OpenLegalAsync(string title, string document)
    {
        var vm = new LegalPageViewModel(title, LegalPageViewModel.AssetPath(document, CultureInfo.CurrentUICulture));
        await Shell.Current.Navigation.PushAsync(new LegalPageView(vm));
    }
}
