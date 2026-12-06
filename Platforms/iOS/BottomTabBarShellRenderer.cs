using Foundation;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Microsoft.Maui.Controls.Platform.Compatibility;
using UIKit;

namespace Tsundoku
{
    // Built with the iOS 27.1 SDK or later, the app fills the iPhone Duo's inner screen. In landscape
    // the system would then move the tab bar into the vertical bar beside the status bar, where Shell's
    // tabs do not show. Opting out of the vertical bar keeps the tab bar at the bottom, as on an iPhone.
    public class BottomTabBarShellRenderer : ShellRenderer
    {
        protected override IShellFlyoutRenderer CreateFlyoutRenderer()
            => new NoVerticalBarFlyoutRenderer { FlyoutTransition = new SlideFlyoutTransition() };
    }

    // The window's root view controller, so its choice applies to the whole window.
    // .NET for iOS 27.0 has no binding for these iOS 27.1 members, so they are exported by name;
    // older iOS versions never ask for them.
    class NoVerticalBarFlyoutRenderer : ShellFlyoutRenderer
    {
        const nint VerticalBarBehaviorDisabled = 1; // UIVerticalBarBehaviorDisabled

        [Export("preferredVerticalBarBehavior")]
        public nint PreferredVerticalBarBehavior => VerticalBarBehaviorDisabled;

        [Export("childViewControllerForPreferredVerticalBarBehavior")]
        public UIViewController? ChildViewControllerForPreferredVerticalBarBehavior => null;
    }
}
