using AnimeQuizMAUI.ViewModels;
using AnimeQuizMAUI.Services;
using Microsoft.Maui.Controls.Shapes;

namespace AnimeQuizMAUI.Views;

public partial class ResultPage : ContentPage
{
    private readonly QuizViewModel _vm;
    private readonly CharacterImageCacheService _imageCacheService;
    private CancellationTokenSource _spinCts = new();

    public ResultPage(QuizViewModel vm, CharacterImageCacheService imageCacheService)
    {
        InitializeComponent();
        _vm = vm;
        _imageCacheService = imageCacheService;
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var ch = _vm.ResultCharacter;
        if (ch is null) return;

        // Fill data
        CharacterImage.Source = await _imageCacheService.GetImageSourceAsync(ch);
        CharName.Text  = ch.Name;
        AnimeName.Text = ch.AnimeName;
        CharDesc.Text  = ch.Description;

        // Accent color
        if (Color.TryParse(ch.AccentColor, out var accent))
        {
            CharName.TextColor  = accent;
            RingBorder.Stroke   = new SolidColorBrush(accent);
        }

        // Trait chips
        TraitsLayout.Children.Clear();
        foreach (var trait in ch.Traits)
        {
            var chip = new Border
            {
                StrokeShape      = new RoundRectangle { CornerRadius = new CornerRadius(20) },
                Stroke           = new SolidColorBrush(Color.FromArgb("#33286A")),
                StrokeThickness  = 1,
                BackgroundColor  = Color.FromArgb("#1A1535"),
                Padding          = new Thickness(14, 6),
                Margin           = new Thickness(4),
                Content          = new Label
                {
                    Text           = trait,
                    FontSize       = 12,
                    FontAttributes = FontAttributes.Bold,
                    TextColor      = Color.FromArgb("#C084FC")
                }
            };
            TraitsLayout.Children.Add(chip);
        }

        // Entrance animations
        LabelYouAre.Opacity     = 0;
        PortraitBorder.Scale    = 0.5;
        PortraitBorder.Opacity  = 0;

        await LabelYouAre.FadeTo(1, 400);
        await Task.WhenAll(
            PortraitBorder.ScaleTo(1.0, 600, Easing.SpringOut),
            PortraitBorder.FadeTo(1, 500)
        );

        // Spin ring
        _spinCts = new CancellationTokenSource();
        _ = SpinRingAsync(_spinCts.Token);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _spinCts.Cancel();
    }

    private async Task SpinRingAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await RingBorder.RotateTo(360, 5000, Easing.Linear);
            if (!ct.IsCancellationRequested)
                RingBorder.Rotation = 0;
        }
    }

    private async void OnRetryTapped(object sender, TappedEventArgs e)
    {
        await RetryButton.ScaleTo(0.96, 80);
        await RetryButton.ScaleTo(1.00, 80);
        await Navigation.PopToRootAsync();
    }

    private async void OnHomeTapped(object sender, TappedEventArgs e)
    {
        await HomeButton.ScaleTo(0.96, 80);
        await HomeButton.ScaleTo(1.00, 80);
        await Navigation.PopToRootAsync();
    }

}
