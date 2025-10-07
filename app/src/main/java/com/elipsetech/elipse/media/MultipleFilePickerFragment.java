package com.elipsetech.elipse.media;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.os.Bundle;
import android.util.Log;

/**
 * Fragment to handle multiple file picker results for MultipleFilePicker
 * Part of UnityServiceBridge architecture
 */
public class MultipleFilePickerFragment extends Fragment {

    private static final String TAG = "MultiplePickerFragment";

    private MultipleFilePicker multipleFilePicker;
    private Intent pickerIntent;

    public void setMultipleFilePicker(MultipleFilePicker picker) {
        this.multipleFilePicker = picker;
    }

    public void setPickerIntent(Intent intent) {
        this.pickerIntent = intent;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setRetainInstance(true);

        if (pickerIntent != null) {
            Log.d(TAG, "Starting multiple file picker activity");
            startActivityForResult(pickerIntent, MultipleFilePicker.REQUEST_CODE_MULTIPLE);
        } else {
            Log.e(TAG, "No picker intent provided");
            cleanup();
        }
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "Activity result received: requestCode=" + requestCode + 
                   ", resultCode=" + resultCode + ", hasData=" + (data != null));

        if (requestCode == MultipleFilePicker.REQUEST_CODE_MULTIPLE) {
            // Process result through MultipleFilePicker
            if (multipleFilePicker != null) {
                multipleFilePicker.processMultipleFileResult(requestCode, resultCode, data);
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