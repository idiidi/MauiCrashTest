using Android.App;
using Android.Content.PM;
using Android.OS;

namespace MauiCrashTest
{
    [Activity(Label = "MauiCrashTest", Theme = "@style/Maui.SplashTheme", MainLauncher = true,
     ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]



    public class MainActivity : MauiAppCompatActivity
    {

        protected override void OnStart()
        {
            base.OnStart();


        }

    }
}