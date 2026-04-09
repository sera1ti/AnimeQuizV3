namespace AnimeQuizMAUI.Services;

public interface IAdsService
{
    Task PreloadRewardedAsync();
    Task<bool> ShowRewardedAsync();
    void ShowBanner();
    void HideBanner();
}
