using MauiCrashTest.ViewModels;

namespace MauiCrashTest.UI.Views
{
    public partial class FrontPageView : ContentPage
    {
        public FrontPageView ( FrontPageViewModel viewModel )
        {
            InitializeComponent ();
            BindingContext = viewModel;
        }
    }
}