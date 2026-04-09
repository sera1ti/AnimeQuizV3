using Android.Content;
using Android.Util;

namespace AnimeQuizMAUI.Services;

public class AdsService : IAdsService
{
#if ANDROID
    private const string BridgeClass = "com/seralt/animequiz/ads/VkAdsBridge";
    private const string InterstitialAction = "com.seralt.animequiz.ads.INTERSTITIAL_RESULT";
    private const string ExtraRequestId = "request_id";
    private const string ExtraShown = "shown";
    private bool _initialized;
    private bool _disabled;
    private string? _pendingRequestId;
    private TaskCompletionSource<bool>? _interstitialTcs;
    private InterstitialReceiver? _receiver;

    public Task PreloadRewardedAsync()
    {
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (_disabled || activity is null)
            return Task.CompletedTask;

        if (!EnsureInitialized(activity))
            return Task.CompletedTask;

        if (!TryCallStaticVoid("preloadInterstitial", "()V"))
            DisableAds("Failed to preload interstitial.");
        return Task.CompletedTask;
    }

    public Task<bool> ShowRewardedAsync()
    {
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (_disabled || activity is null)
            return Task.FromResult(false);

        if (!EnsureInitialized(activity) || !EnsureReceiver(activity))
            return Task.FromResult(false);

        _pendingRequestId = Guid.NewGuid().ToString("N");
        _interstitialTcs = new TaskCompletionSource<bool>();

        using var jRequestId = new Java.Lang.String(_pendingRequestId);
        var args = new Android.Runtime.JValue[] { new(activity), new(jRequestId) };
        if (!TryCallStaticVoid("showInterstitial", "(Landroid/app/Activity;Ljava/lang/String;)V", args))
        {
            DisableAds("Failed to show interstitial.");
            _interstitialTcs.TrySetResult(false);
        }

        return _interstitialTcs.Task;
    }

    public void ShowBanner()
    {
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (_disabled || activity is null)
            return;

        if (!EnsureInitialized(activity))
            return;

        var args = new Android.Runtime.JValue[] { new(activity) };
        if (!TryCallStaticVoid("showBanner", "(Landroid/app/Activity;)V", args))
            DisableAds("Failed to show banner.");
    }

    public void HideBanner()
    {
        if (_disabled)
            return;

        _ = TryCallStaticVoid("hideBanner", "()V");
    }

    private bool EnsureInitialized(Android.App.Activity activity)
    {
        if (_initialized)
            return true;

        var testIds = string.IsNullOrWhiteSpace(AdsSettings.VkAdsTestDeviceInstanceIds)
            ? null
            : AdsSettings.VkAdsTestDeviceInstanceIds.Trim();
        using var jTestIds = testIds is null ? null : new Java.Lang.String(testIds);
        var testIdsJni = jTestIds is not null
            ? new Android.Runtime.JValue(jTestIds)
            : new Android.Runtime.JValue(IntPtr.Zero);
        var args = new Android.Runtime.JValue[]
        {
            new(activity),
            new(AdsSettings.BannerSlotId),
            new(AdsSettings.InterstitialSlotId),
            testIdsJni
        };
        if (!TryCallStaticVoid("init", "(Landroid/app/Activity;IILjava/lang/String;)V", args))
        {
            DisableAds("Failed to initialize VK Ads bridge.");
            return false;
        }

        _initialized = true;
        return true;
    }

    private bool TryCallStaticVoid(string methodName, string signature, params Android.Runtime.JValue[] args)
    {
        try
        {
            var cls = Android.Runtime.JNIEnv.FindClass(BridgeClass);
            var methodId = Android.Runtime.JNIEnv.GetStaticMethodID(cls, methodName, signature);
            Android.Runtime.JNIEnv.CallStaticVoidMethod(cls, methodId, args);
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn("AdsService", $"JNI call failed ({methodName}): {ex}");
            return false;
        }
    }

    private void DisableAds(string reason)
    {
        _disabled = true;
        _interstitialTcs?.TrySetResult(false);
        Log.Warn("AdsService", $"VK Ads disabled: {reason}");
    }

    private bool EnsureReceiver(Android.App.Activity activity)
    {
        if (_receiver is not null)
            return true;

        _receiver = new InterstitialReceiver((requestId, shown) =>
        {
            if (requestId != _pendingRequestId)
                return;

            _pendingRequestId = null;
            _interstitialTcs?.TrySetResult(shown);
        });

        try
        {
            activity.RegisterReceiver(_receiver, new IntentFilter(InterstitialAction));
            return true;
        }
        catch (Exception ex)
        {
            Log.Warn("AdsService", $"RegisterReceiver failed: {ex}");
            DisableAds("Failed to register interstitial receiver.");
            return false;
        }
    }

    private sealed class InterstitialReceiver : BroadcastReceiver
    {
        private readonly Action<string?, bool> _callback;

        public InterstitialReceiver(Action<string?, bool> callback) => _callback = callback;

        public override void OnReceive(Context? context, Intent? intent)
        {
            if (intent is null)
                return;

            var requestId = intent.GetStringExtra(ExtraRequestId);
            var shown = intent.GetBooleanExtra(ExtraShown, false);
            _callback(requestId, shown);
        }
    }
#else
    public Task PreloadRewardedAsync() => Task.CompletedTask;
    public Task<bool> ShowRewardedAsync() => Task.FromResult(false);
    public void ShowBanner() { }
    public void HideBanner() { }
#endif
}
