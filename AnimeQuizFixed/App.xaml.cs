using AnimeQuizMAUI.Views;

namespace AnimeQuizMAUI;

public partial class App : Application
{
    private readonly NavigationPage _rootPage;

    public App(SplashPage splashPage)
    {
        InitializeComponent();

        _rootPage = new NavigationPage(splashPage)
        {
            BarBackgroundColor = Color.FromArgb("#0A0812"),
            BarTextColor = Color.FromArgb("#F0EEFF")
        };

        // Hide nav bar on all pages
        NavigationPage.SetHasNavigationBar(splashPage, false);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(_rootPage);
    }
}
