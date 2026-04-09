package com.seralt.animequiz.ads;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;

import androidx.annotation.NonNull;

import com.my.target.ads.InterstitialAd;
import com.my.target.ads.MyTargetView;
import com.my.target.common.MyTargetConfig;
import com.my.target.common.MyTargetManager;
import com.my.target.common.models.IAdLoadingError;

import android.content.pm.ApplicationInfo;

public final class VkAdsBridge {
    private static final String TAG = "VkAdsBridge";
    public static final String ACTION_INTERSTITIAL_RESULT = "com.seralt.animequiz.ads.INTERSTITIAL_RESULT";
    public static final String EXTRA_REQUEST_ID = "request_id";
    public static final String EXTRA_SHOWN = "shown";

    private static int bannerSlotId;
    private static int interstitialSlotId;
    private static MyTargetView bannerView;
    private static FrameLayout bannerContainer;
    private static InterstitialAd interstitialAd;
    private static boolean interstitialLoaded;
    private static String pendingInterstitialRequestId;

    private VkAdsBridge() {}

    /** Same idea as BuildConfig.DEBUG: no test mode in typical release APKs (not debuggable). */
    private static boolean isDebuggableApp(Activity activity) {
        if (activity == null) return false;
        return (activity.getApplicationInfo().flags & ApplicationInfo.FLAG_DEBUGGABLE) != 0;
    }

    private static boolean shouldApplyTestDevices(Activity activity, String testDeviceIds) {
        if (!isDebuggableApp(activity) || testDeviceIds == null) return false;
        for (String part : testDeviceIds.split(",")) {
            if (!part.trim().isEmpty()) return true;
        }
        return false;
    }

    /**
     * @param testDeviceIds optional comma-separated Device instanceId values from Logcat (myTarget test mode).
     *                      Applied only for debuggable builds ({@link ApplicationInfo#FLAG_DEBUGGABLE}).
     */
    public static void init(Activity activity, int bannerSlot, int interstitialSlot, String testDeviceIds) {
        bannerSlotId = bannerSlot;
        interstitialSlotId = interstitialSlot;
        if (activity == null || interstitialSlotId <= 0) {
            Log.w(TAG, "init skipped: activity is null or invalid interstitial slot");
            return;
        }

        Log.d(TAG, "init: bannerSlot=" + bannerSlotId + ", interstitialSlot=" + interstitialSlotId);

        if (shouldApplyTestDevices(activity, testDeviceIds)) {
            MyTargetConfig.Builder builder = new MyTargetConfig.Builder();
            int appliedCount = 0;
            for (String part : testDeviceIds.split(",")) {
                String id = part.trim();
                if (!id.isEmpty()) {
                    builder.withTestDevices(id);
                    appliedCount++;
                }
            }
            MyTargetManager.setSdkConfig(builder.build());
            Log.d(TAG, "myTarget test mode enabled for devices: " + appliedCount);
        } else {
            Log.d(TAG, "myTarget test mode not applied (non-debuggable or empty ids)");
        }

        interstitialAd = new InterstitialAd(interstitialSlotId, activity);
        interstitialAd.setListener(new InterstitialAd.InterstitialAdListener() {
            @Override
            public void onLoad(@NonNull InterstitialAd ad) {
                interstitialLoaded = true;
                Log.d(TAG, "interstitial onLoad");
                if (pendingInterstitialRequestId != null) ad.show();
            }

            @Override
            public void onNoAd(@NonNull IAdLoadingError adLoadingError, @NonNull InterstitialAd ad) {
                interstitialLoaded = false;
                Log.w(TAG, "interstitial onNoAd: " + adLoadingError);
                notifyInterstitialResult(activity, false);
            }

            @Override public void onClick(@NonNull InterstitialAd ad) {}
            @Override public void onDisplay(@NonNull InterstitialAd ad) {}

            @Override
            public void onDismiss(@NonNull InterstitialAd ad) {
                interstitialLoaded = false;
                Log.d(TAG, "interstitial onDismiss");
                notifyInterstitialResult(activity, true);
            }

            @Override
            public void onVideoCompleted(@NonNull InterstitialAd ad) {
                // No-op: for fullscreen ads we return result on dismiss.
            }
        });
    }

    public static void preloadInterstitial() {
        if (interstitialAd != null) {
            Log.d(TAG, "preloadInterstitial: load requested");
            interstitialAd.load();
        } else {
            Log.w(TAG, "preloadInterstitial skipped: interstitialAd is null");
        }
    }

    public static void showInterstitial(Activity activity, String requestId) {
        if (activity == null || interstitialAd == null) {
            Log.w(TAG, "showInterstitial failed: activity/interstitialAd is null, requestId=" + requestId);
            sendResultBroadcast(activity, requestId, false);
            return;
        }
        Log.d(TAG, "showInterstitial: requestId=" + requestId + ", loaded=" + interstitialLoaded);
        pendingInterstitialRequestId = requestId;
        if (interstitialLoaded) interstitialAd.show();
        else interstitialAd.load();
    }

    public static void showBanner(Activity activity) {
        if (activity == null || bannerSlotId <= 0 || bannerContainer != null) {
            Log.w(TAG, "showBanner skipped: invalid state (activity/slot/container)");
            return;
        }
        Log.d(TAG, "showBanner: slot=" + bannerSlotId + ", loading");

        bannerContainer = new FrameLayout(activity);
        FrameLayout.LayoutParams containerParams = new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MATCH_PARENT,
            ViewGroup.LayoutParams.WRAP_CONTENT,
            Gravity.BOTTOM
        );
        bannerContainer.setLayoutParams(containerParams);

        bannerView = new MyTargetView(activity);
        bannerView.setSlotId(bannerSlotId);
        bannerView.setListener(new MyTargetView.MyTargetViewListener() {
            @Override
            public void onLoad(@NonNull MyTargetView myTargetView) {
                Log.d(TAG, "banner onLoad");
                if (bannerContainer.getChildCount() == 0) bannerContainer.addView(myTargetView);
                View root = activity.findViewById(android.R.id.content);
                if (root instanceof ViewGroup && bannerContainer.getParent() == null) {
                    ((ViewGroup) root).addView(bannerContainer);
                }
            }
            @Override
            public void onNoAd(@NonNull IAdLoadingError adLoadingError, @NonNull MyTargetView myTargetView) {
                Log.w(TAG, "banner onNoAd: " + adLoadingError);
            }
            @Override public void onShow(@NonNull MyTargetView myTargetView) {}
            @Override public void onClick(@NonNull MyTargetView myTargetView) {}
        });
        bannerView.load();
    }

    public static void hideBanner() {
        if (bannerView != null) {
            bannerView.destroy();
            bannerView = null;
        }
        if (bannerContainer != null && bannerContainer.getParent() instanceof ViewGroup) {
            ((ViewGroup) bannerContainer.getParent()).removeView(bannerContainer);
        }
        bannerContainer = null;
    }

    private static void notifyInterstitialResult(Activity activity, boolean shown) {
        String requestId = pendingInterstitialRequestId;
        pendingInterstitialRequestId = null;
        sendResultBroadcast(activity, requestId, shown);
    }

    private static void sendResultBroadcast(Activity activity, String requestId, boolean shown) {
        if (activity == null || requestId == null) return;
        Intent intent = new Intent(ACTION_INTERSTITIAL_RESULT);
        intent.setPackage(activity.getPackageName());
        intent.putExtra(EXTRA_REQUEST_ID, requestId);
        intent.putExtra(EXTRA_SHOWN, shown);
        activity.sendBroadcast(intent);
    }
}
