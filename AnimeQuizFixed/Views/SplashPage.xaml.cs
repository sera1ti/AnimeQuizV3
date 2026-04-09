using AnimeQuizMAUI.ViewModels;
using AnimeQuizMAUI.Models;
using AnimeQuizMAUI.Services;

namespace AnimeQuizMAUI.Views;

public partial class SplashPage : ContentPage
{
    private readonly QuizViewModel _vm;
    private readonly TestHistoryService _historyService;
    private readonly CharacterImageCacheService _imageCacheService;
    private readonly IAdsService _adsService;

    public SplashPage(
        QuizViewModel vm,
        TestHistoryService historyService,
        CharacterImageCacheService imageCacheService,
        IAdsService adsService)
    {
        InitializeComponent();
        _vm = vm;
        _historyService = historyService;
        _imageCacheService = imageCacheService;
        _adsService = adsService;
        NavigationPage.SetHasNavigationBar(this, false);
    }

    private async void OnStartTapped(object sender, TappedEventArgs e)
    {
        await StartButton.ScaleTo(0.96, 80);
        await StartButton.ScaleTo(1.00, 80);

        _vm.StartQuiz();

        var quizPage = new QuizPage(_vm, _imageCacheService, _adsService);
        NavigationPage.SetHasNavigationBar(quizPage, false);
        await Navigation.PushAsync(quizPage);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await SetRandomCharacterPreviewsAsync();
        _ = _imageCacheService.PrefetchAsync(QuizData.Characters);

        // Entrance animation
        LogoBorder.Scale   = 0.6;
        LogoBorder.Opacity = 0;
        await Task.WhenAll(
            LogoBorder.ScaleTo(1.0, 600, Easing.SpringOut),
            LogoBorder.FadeTo(1.0, 400)
        );
    }

    private async void OnHistoryTapped(object sender, TappedEventArgs e)
    {
        await HistoryButton.ScaleTo(0.96, 80);
        await HistoryButton.ScaleTo(1.00, 80);
        await Navigation.PushAsync(new HistoryPage(_historyService));
    }

    private async Task SetRandomCharacterPreviewsAsync()
    {
        var picks = QuizData.Characters
            .OrderBy(_ => Random.Shared.Next())
            .Take(3)
            .ToArray();

        if (picks.Length < 3)
            return;

        PreviewImageA.Source = await _imageCacheService.GetImageSourceAsync(picks[0]);
        PreviewImageB.Source = await _imageCacheService.GetImageSourceAsync(picks[1]);
        PreviewImageC.Source = await _imageCacheService.GetImageSourceAsync(picks[2]);
    }
}
