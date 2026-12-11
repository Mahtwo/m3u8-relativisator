using Android.App;
using Android.Content.PM;

namespace M3u8R
{
	//Default theme is @style/Maui.SplashTheme but its splash screen has a custom background color even when not specified
	//Android's default splash screen background color is white or black depending on dark theme
	// editorconfig-checker-disable-next-line line too long but it is unmodified from MAUI project template
	[Activity(Theme = "@style/Maui.MainTheme.NoActionBar", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
	public class MainActivity : MauiAppCompatActivity
	{
	}
}
