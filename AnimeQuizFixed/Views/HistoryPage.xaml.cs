using AnimeQuizMAUI.Services;

namespace AnimeQuizMAUI.Views;

public partial class HistoryPage : ContentPage
{
    private readonly TestHistoryService _historyService;

    public HistoryPage(TestHistoryService historyService)
    {
        InitializeComponent();
        _historyService = historyService;
        NavigationPage.SetHasNavigationBar(this, false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var history = await _historyService.GetHistoryAsync();
        TotalRunsLabel.Text = $"{history.Count} прохождений";

        HistoryCollection.ItemsSource = history.Select(h => new
        {
            h.CharacterName,
            h.AnimeName,
            LocalTimeText = h.TimestampUtc.ToLocalTime().ToString("dd.MM.yyyy HH:mm")
        }).ToList();
    }
}
