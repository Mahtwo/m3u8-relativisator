using Android.App;
using Android.Content.PM;
using Android.OS;

namespace M3u8R
{
    //Default theme is @style/Maui.SplashTheme but its splash screen has a custom background color even when not specified
    //Android's default splash screen background color is white or black depending on dark theme
    [Activity(Theme = "@style/Maui.MainTheme.NoActionBar", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
    }
}
