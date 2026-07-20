#if ANDROID
using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace Rayo;

[Activity(
    Label = "RAYO",
    Theme = "@android:style/Theme.DeviceDefault.NoActionBar",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}
#endif