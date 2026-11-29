using Tsundoku.Resources;
using Tsundoku.ViewModels;

namespace Tsundoku.Views;

public partial class LegalPageView : ContentPage
{
    private readonly LegalPageViewModel _vm;

    public LegalPageView(LegalPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await _vm.LoadAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(AppResources.Error, ex.Message, "OK");
        }
    }

    // Links in the documents (third-party policies, contact) open in the browser, not in this page.
    private async void OnNavigating(object? sender, WebNavigatingEventArgs e)
    {
        if (!Uri.TryCreate(e.Url, UriKind.Absolute, out var uri)) return;
        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeMailto) return;
        e.Cancel = true;
        try
        {
            await Launcher.Default.OpenAsync(uri);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(AppResources.Error, ex.Message, "OK");
        }
    }
}
