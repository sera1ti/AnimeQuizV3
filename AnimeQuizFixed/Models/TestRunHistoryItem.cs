namespace AnimeQuizMAUI.Models;

public class TestRunHistoryItem
{
    public DateTime TimestampUtc { get; set; }
    public string CharacterId { get; set; } = string.Empty;
    public string CharacterName { get; set; } = string.Empty;
    public string AnimeName { get; set; } = string.Empty;
}
