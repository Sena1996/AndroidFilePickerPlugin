package com.elipsetech.elipse.media;
import com.elipsetech.elipse.core.SecureLogger;

import android.app.Activity;
import android.app.AlertDialog;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.provider.Settings;
import android.util.Log;

import androidx.core.app.ActivityCompat;
import androidx.core.content.ContextCompat;

import com.unity3d.player.UnityPlayer;

/**
 * Handles Android runtime permissions
 * Created by Elipse
 */
public class PermissionManager {

    private static final String TAG = "ElipsePermManager";
    private static final int PERMISSION_REQUEST_CODE = 9001;

    private Context context;
    private static PermissionCallback pendingCallback;

    public interface PermissionCallback {
        void onResult(boolean granted);
    }

    public PermissionManager(Context context) {
        this.context = context;
    }

    /**
     * Request a single permission with detailed rationale
     */
    public void requestPermission(String permission, String rationale, PermissionCallback callback) {
        Activity activity = UnityPlayer.currentActivity;

        // Check if already granted
        if (ContextCompat.checkSelfPermission(context, permission) == PackageManager.PERMISSION_GRANTED) {
            SecureLogger.d(TAG, "Permission already granted: " + permission);
            callback.onResult(true);
            return;
        }

        // Store callback for result handling
        pendingCallback = callback;

        // Check if should show rationale
        if (ActivityCompat.shouldShowRequestPermissionRationale(activity, permission)) {
            // Show detailed explanation dialog
            showRationaleDialog(activity, getDetailedRationale(permission, rationale), () -> {
                ActivityCompat.requestPermissions(
                        activity,
                        new String[]{permission},
                        PERMISSION_REQUEST_CODE
                );
            });
        } else {
            // Request permission directly
            ActivityCompat.requestPermissions(
                    activity,
                    new String[]{permission},
                    PERMISSION_REQUEST_CODE
            );
        }
    }

    /**
     * Get detailed rationale for specific permission
     */
    private String getDetailedRationale(String permission, String customRationale) {
        String baseMessage = customRationale + "\n\n";
        
        switch (permission) {
            case "android.permission.READ_MEDIA_IMAGES":
                return baseMessage + 
                       "• This permission allows the app to read image files you select\n" +
                       "• Your images are NOT uploaded to any server\n" +
                       "• Files are processed locally on your device only\n" +
                       "• You have full control over which images to share";
                       
            case "android.permission.READ_MEDIA_VIDEO":
                return baseMessage + 
                       "• This permission allows the app to read video files you select\n" +
                       "• Your videos remain private and local to your device\n" +
                       "• No video data is transmitted over the internet\n" +
                       "• You choose which videos to make available";
                       
            case "android.permission.READ_MEDIA_AUDIO":
                return baseMessage + 
                       "• This permission allows the app to read audio files you select\n" +
                       "• Audio files are processed locally without network access\n" +
                       "• Your audio content remains private\n" +
                       "• Only files you explicitly select are accessible";
                       
            case "android.permission.CAMERA":
                return baseMessage + 
                       "• This permission allows the app to use your device's camera\n" +
                       "• Photos/videos are saved locally to your device\n" +
                       "• No camera data is shared with external services\n" +
                       "• You control when the camera is activated";
                       
            case "android.permission.RECORD_AUDIO":
                return baseMessage + 
                       "• This permission allows recording audio for videos\n" +
                       "• Audio is recorded only during video capture\n" +
                       "• Recordings are stored locally on your device\n" +
                       "• No audio data leaves your device";
                       
            case "android.permission.READ_EXTERNAL_STORAGE":
                return baseMessage + 
                       "• This permission allows reading files you select\n" +
                       "• Only files you choose are accessible\n" +
                       "• Files are processed locally without internet access\n" +
                       "• Your data privacy is fully protected";
                       
            default:
                return baseMessage + "This permission is required for the app to function properly.";
        }
    }

    /**
     * Show rationale dialog
     */
    private void showRationaleDialog(Activity activity, String message, Runnable onAccept) {
        activity.runOnUiThread(() -> {
            new AlertDialog.Builder(activity)
                    .setTitle("Permission Required")
                    .setMessage(message)
                    .setPositiveButton("Grant Permission", (dialog, which) -> {
                        onAccept.run();
                    })
                    .setNegativeButton("Cancel", (dialog, which) -> {
                        if (pendingCallback != null) {
                            pendingCallback.onResult(false);
                            pendingCallback = null;
                        }
                    })
                    .setCancelable(false)
                    .show();
        });
    }

    /**
     * Handle permission result - Call this from Unity's Activity
     */
    public static void onRequestPermissionsResult(int requestCode, String[] permissions, int[] grantResults) {
        if (requestCode == PERMISSION_REQUEST_CODE) {
            boolean granted = grantResults.length > 0 &&
                    grantResults[0] == PackageManager.PERMISSION_GRANTED;

            SecureLogger.d(TAG, "Permission result: " + granted);

            if (pendingCallback != null) {
                pendingCallback.onResult(granted);
                pendingCallback = null;
            }
        }
    }

    /**
     * Check if permission is permanently denied
     */
    public boolean isPermissionPermanentlyDenied(String permission) {
        Activity activity = UnityPlayer.currentActivity;

        if (ContextCompat.checkSelfPermission(context, permission) == PackageManager.PERMISSION_DENIED) {
            return !ActivityCompat.shouldShowRequestPermissionRationale(activity, permission);
        }

        return false;
    }

    /**
     * Open app settings
     */
    public void openAppSettings() {
        Activity activity = UnityPlayer.currentActivity;
        Intent intent = new Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS);
        Uri uri = Uri.fromParts("package", activity.getPackageName(), null);
        intent.setData(uri);
        activity.startActivity(intent);
    }
}
