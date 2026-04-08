namespace AnimeQuizMAUI.Models;

public class Answer
{
    public string Text { get; set; } = string.Empty;
    public Dictionary<string, int> Weights { get; set; } = new();
}

public class Question
{
    public string Text { get; set; } = string.Empty;
    public List<Answer> Answers { get; set; } = new();
}
