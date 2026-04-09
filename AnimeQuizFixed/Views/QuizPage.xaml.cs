using AnimeQuizMAUI.ViewModels;
using AnimeQuizMAUI.Services;

namespace AnimeQuizMAUI.Views;

public partial class QuizPage : ContentPage
{
    private readonly QuizViewModel _vm;
    private readonly CharacterImageCacheService _imageCacheService;
    private readonly IAdsService _adsService;
    private Border[] _buttons = Array.Empty<Border>();
    private Label[]  _labels  = Array.Empty<Label>();

    public QuizPage(QuizViewModel vm, CharacterImageCacheService imageCacheService, IAdsService adsService)
    {
        InitializeComponent();
        _vm = vm;
        _imageCacheService = imageCacheService;
        _adsService = adsService;

        _buttons = new[] { Btn0, Btn1, Btn2, Btn3 };
        _labels  = new[] { Txt0, Txt1, Txt2, Txt3 };

        // When quiz finishes — navigate to result
        vm.OnQuizFinished = async () =>
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                _ = await _adsService.ShowRewardedAsync();
                await Navigation.PushAsync(new ResultPage(vm, _imageCacheService));
            });

        // Track SizeChanged on the named BoxView
        ProgressTrack.SizeChanged += (_, _) => UpdateProgressBar();

        // React to VM changes
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(vm.CurrentQuestion))
                MainThread.BeginInvokeOnMainThread(RenderQuestion);

            if (e.PropertyName == nameof(vm.ProgressValue))
                MainThread.BeginInvokeOnMainThread(UpdateProgressBar);
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _adsService.ShowBanner();
        _ = _adsService.PreloadRewardedAsync();
        RenderQuestion();
        UpdateProgressBar();
        _ = AnimateCardInAsync();
    }

    // ── FIX: release callback so GC can collect old pages ──
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _adsService.HideBanner();
        _vm.OnQuizFinished = null;
    }

    // ── Populate question + answers ────────────────────────
    private void RenderQuestion()
    {
        var q = _vm.CurrentQuestion;
        if (q is null) return;

        QuestionNumber.Text = $"ВОПРОС {_vm.CurrentIndex + 1}";
        QuestionText.Text   = q.Text;

        for (int i = 0; i < _labels.Length; i++)
        {
            _labels[i].Text      = i < q.Answers.Count ? q.Answers[i].Text : string.Empty;
            _buttons[i].IsVisible = i < q.Answers.Count;
        }

        ResetButtonStyles();
        _ = AnimateCardInAsync();
    }

    // ── Card entrance animation ────────────────────────────
    private async Task AnimateCardInAsync()
    {
        QuestionCard.TranslationY = 28;
        QuestionCard.Opacity = 0;
        await Task.WhenAll(
            QuestionCard.TranslateTo(0, 0, 330, Easing.CubicOut),
            QuestionCard.FadeTo(1, 270)
        );

        var tasks = _buttons.Select((btn, i) => Task.Run(async () =>
        {
            await Task.Delay(70 + i * 70);
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                btn.TranslationX = -18;
                btn.Opacity = 0;
                await Task.WhenAll(
                    btn.TranslateTo(0, 0, 290, Easing.CubicOut),
                    btn.FadeTo(1, 240)
                );
            });
        }));
        await Task.WhenAll(tasks);
    }

    // ── Answer tap ────────────────────────────────────────
    private async void OnAnswerTapped(object sender, TappedEventArgs e)
    {
        if (_vm.IsAnswerLocked) return;
        if (e.Parameter is not string param || !int.TryParse(param, out int idx)) return;

        var btn = _buttons[idx];
        await btn.ScaleTo(0.96, 60);
        await btn.ScaleTo(1.00, 60);

        HighlightSelected(idx);
        await _vm.SelectAnswerCommand.ExecuteAsync(idx);
    }

    private void HighlightSelected(int sel)
    {
        for (int i = 0; i < _buttons.Length; i++)
        {
            if (i == sel)
            {
                _buttons[i].BackgroundColor = Color.FromArgb("#2D1B4E");
                _buttons[i].Stroke = new SolidColorBrush(Color.FromArgb("#C084FC"));
                _labels[i].TextColor = Color.FromArgb("#F0EEFF");
            }
            else
            {
                _buttons[i].Opacity = 0.32;
            }
        }
    }

    private void ResetButtonStyles()
    {
        foreach (var btn in _buttons)
        {
            btn.BackgroundColor = Color.FromArgb("#13102A");
            btn.Stroke = new SolidColorBrush(Color.FromArgb("#33286A"));
            btn.Opacity = 1;
        }
        foreach (var lbl in _labels)
            lbl.TextColor = Color.FromArgb("#A09CC0");
    }

    // ── Progress bar ──────────────────────────────────────
    private void UpdateProgressBar()
    {
        double w = ProgressTrack.Width > 0 ? ProgressTrack.Width * _vm.ProgressValue : 0;
        ProgressFill.WidthRequest = Math.Max(0, w);
        ProgressLabel.Text = _vm.ProgressLabel;
    }
}
