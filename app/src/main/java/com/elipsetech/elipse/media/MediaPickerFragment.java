package com.elipsetech.elipse.media;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.util.Log;

/**
 * Fragment to handle media picker results for MediaServiceBridge
 * Part of UnityServiceBridge architecture
 */
public class MediaPickerFragment extends Fragment {

    private static final String TAG = "MediaPickerFragment";
    private static final int REQUEST_CODE = 1234;

    private MediaServiceBridge mediaServiceBridge;
    private Intent pickerIntent;

    public void setMediaServiceBridge(MediaServiceBridge bridge) {
        this.mediaServiceBridge = bridge;
    }

    public void setPickerIntent(Intent intent) {
        this.pickerIntent = intent;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setRetainInstance(true);

        if (pickerIntent != null) {
            Log.d(TAG, "Starting media picker activity");
            startActivityForResult(pickerIntent, REQUEST_CODE);
        } else {
            Log.e(TAG, "No picker intent provided");
            cleanup();
        }
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "Activity result received: requestCode=" + requestCode + 
                   ", resultCode=" + resultCode + ", hasData=" + (data != null));

        if (requestCode == REQUEST_CODE) {
            Uri selectedUri = null;

            if (resultCode == Activity.RESULT_OK && data != null) {
                selectedUri = data.getData();
                Log.d(TAG, "File selected successfully");
            } else {
                Log.d(TAG, "File selection cancelled or failed");
            }

            // Process result through MediaServiceBridge
            if (mediaServiceBridge != null) {
                mediaServiceBridge.processSelectedFile(selectedUri);
            }

            // Clean up fragment
            cleanup();
        }

        super.onActivityResult(requestCode, resultCode, data);
    }

    private void cleanup() {
        try {
            if (getFragmentManager() != null) {
                getFragmentManager().beginTransaction().remove(this).commit();
            }
        } catch (Exception e) {
            Log.e(TAG, "Error removing fragment: " + e.getMessage());
        }
    }
}