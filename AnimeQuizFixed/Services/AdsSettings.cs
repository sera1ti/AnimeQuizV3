namespace AnimeQuizMAUI.Services;

public static class AdsSettings
{
    // VK Ads slot IDs provided by project owner.
    public const int BannerSlotId = 1994865;
    public const int InterstitialSlotId = 1994968;

    /// <summary>
    /// Android VK (myTarget) test mode: Device instanceId из Logcat (один или несколько через запятую).
    /// На устройстве применяется только если APK debuggable (<c>ApplicationInfo.FLAG_DEBUGGABLE</c>); обычный Release в магазине — нет.
    /// </summary>
    public const string VkAdsTestDeviceInstanceIds = "";
}
