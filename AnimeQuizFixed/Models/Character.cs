namespace AnimeQuizMAUI.Models;

public class Character
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string AnimeName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Traits { get; set; } = new();
    public string AccentColor { get; set; } = "#C084FC";
}
