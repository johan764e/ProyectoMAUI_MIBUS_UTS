using Android.App;
using Android.Content.PM;
using Microsoft.Maui;

namespace MAUI_MIBUS_UTS;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = (ConfigChanges.Density | ConfigChanges.Orientation | ConfigChanges.ScreenLayout | ConfigChanges.ScreenSize | ConfigChanges.SmallestScreenSize | ConfigChanges.UiMode))]
public class MainActivity : MauiAppCompatActivity
{
}
