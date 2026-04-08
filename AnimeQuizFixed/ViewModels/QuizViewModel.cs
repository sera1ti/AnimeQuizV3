using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AnimeQuizMAUI.Models;
using AnimeQuizMAUI.Services;

namespace AnimeQuizMAUI.ViewModels;

public partial class QuizViewModel : ObservableObject
{
    // ── State ──────────────────────────────────────────────
    private readonly List<Question> _questions = QuizData.Questions;
    private readonly Dictionary<string, int> _scores = new();
    private readonly TestHistoryService _historyService;

    [ObservableProperty] private int _currentIndex = 0;
    [ObservableProperty] private Question? _currentQuestion;
    [ObservableProperty] private double _progressValue = 0;
    [ObservableProperty] private string _progressLabel = $"1 / {QuizData.Questions.Count}";
    [ObservableProperty] private bool _isAnswerLocked = false;
    [ObservableProperty] private int _selectedAnswerIndex = -1;
    [ObservableProperty] private Character? _resultCharacter;

    // Navigation callbacks (set by Shell/Page)
    public Action? OnQuizFinished { get; set; }

    public QuizViewModel(TestHistoryService historyService)
    {
        _historyService = historyService;
    }

    // ── Init ───────────────────────────────────────────────
    public void StartQuiz()
    {
        _scores.Clear();
        foreach (var c in QuizData.Characters)
            _scores[c.Id] = 0;

        CurrentIndex = 0;
        SelectedAnswerIndex = -1;
        IsAnswerLocked = false;
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        CurrentQuestion = _questions[CurrentIndex];
        ProgressValue = (double)CurrentIndex / _questions.Count;
        ProgressLabel = $"{CurrentIndex + 1} / {_questions.Count}";
        SelectedAnswerIndex = -1;
        IsAnswerLocked = false;
    }

    // ── Answer selection ───────────────────────────────────
    [RelayCommand]
    public async Task SelectAnswer(int index)
    {
        if (IsAnswerLocked || CurrentQuestion is null) return;
        IsAnswerLocked = true;
        SelectedAnswerIndex = index;

        var answer = CurrentQuestion.Answers[index];
        foreach (var (id, score) in answer.Weights)
        {
            if (_scores.ContainsKey(id))
                _scores[id] += score;
        }

        await Task.Delay(500);

        CurrentIndex++;
        if (CurrentIndex < _questions.Count)
        {
            LoadQuestion();
        }
        else
        {
            ProgressValue = 1.0;
            ProgressLabel = $"{_questions.Count} / {_questions.Count}";
            CalculateResult();
            if (ResultCharacter is not null)
                await _historyService.AddRunAsync(ResultCharacter);
            OnQuizFinished?.Invoke();
        }
    }

    // ── Result ─────────────────────────────────────────────
    private void CalculateResult()
    {
        var winnerId = _scores.OrderByDescending(x => x.Value).First().Key;
        ResultCharacter = QuizData.Characters.First(c => c.Id == winnerId);
    }

    // ── Answer button appearance helpers ──────────────────
    public Color GetAnswerBackground(int index)
    {
        if (!IsAnswerLocked) return Color.FromArgb("#1A1535");
        if (index == SelectedAnswerIndex) return Color.FromArgb("#2D1B4E");
        return Color.FromArgb("#1A1535");
    }

    public Color GetAnswerBorderColor(int index)
    {
        if (!IsAnswerLocked) return Color.FromArgb("#33286A");
        if (index == SelectedAnswerIndex) return Color.FromArgb("#C084FC");
        return Color.FromArgb("#1F1A3D");
    }

    public Color GetAnswerTextColor(int index)
    {
        if (!IsAnswerLocked) return Color.FromArgb("#A09CC0");
        if (index == SelectedAnswerIndex) return Color.FromArgb("#F0EEFF");
        return Color.FromArgb("#5A5580");
    }
}
