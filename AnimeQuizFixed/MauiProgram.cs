using AnimeQuizMAUI.ViewModels;
using AnimeQuizMAUI.Views;
using AnimeQuizMAUI.Services;

namespace AnimeQuizMAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
            });

        // Services
        builder.Services.AddSingleton<TestHistoryService>();
        builder.Services.AddSingleton<CharacterImageCacheService>();
        builder.Services.AddSingleton<IAdsService, AdsService>();
        // ViewModel
        builder.Services.AddSingleton<QuizViewModel>();
        // Pages
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<QuizPage>();
        builder.Services.AddTransient<ResultPage>();
        builder.Services.AddTransient<HistoryPage>();

        return builder.Build();
    }
}
