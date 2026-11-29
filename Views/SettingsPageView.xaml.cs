using Tsundoku.ViewModels;

namespace Tsundoku.Views;

public partial class SettingsPageView : ContentPage
{
    public SettingsPageView(SettingsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
