package com.elipseTechnology.sena.devApp.template.utils.filepicker;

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
     * Request a single permission
     */
    public void requestPermission(String permission, String rationale, PermissionCallback callback) {
        Activity activity = UnityPlayer.currentActivity;

        // Check if already granted
        if (ContextCompat.checkSelfPermission(context, permission) == PackageManager.PERMISSION_GRANTED) {
            Log.d(TAG, "Permission already granted: " + permission);
            callback.onResult(true);
            return;
        }

        // Store callback for result handling
        pendingCallback = callback;

        // Check if should show rationale
        if (ActivityCompat.shouldShowRequestPermissionRationale(activity, permission)) {
            // Show explanation dialog
            showRationaleDialog(activity, rationale, () -> {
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

            Log.d(TAG, "Permission result: " + granted);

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
