package com.elipseTechnology.sena.devApp.template.utils.filepicker;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.util.Log;

/**
 * Fragment to handle file picker result
 * Created by Elipse
 */
public class FilePickerFragment extends Fragment {

    private static final String TAG = "ElipsePickerFragment";
    private static final int REQUEST_CODE = 1234;

    private SecureFilePicker filePicker;
    private Intent pickerIntent;

    public void setFilePicker(SecureFilePicker picker) {
        this.filePicker = picker;
    }

    public void setIntent(Intent intent) {
        this.pickerIntent = intent;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setRetainInstance(true);

        if (pickerIntent != null) {
            Log.d(TAG, "Starting file picker activity");
            startActivityForResult(pickerIntent, REQUEST_CODE);
        }
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "Activity result: requestCode=" + requestCode + ", resultCode=" + resultCode);

        if (requestCode == REQUEST_CODE) {
            Uri uri = null;

            if (resultCode == Activity.RESULT_OK && data != null) {
                uri = data.getData();
                Log.d(TAG, "File selected: " + uri);
            } else {
                Log.d(TAG, "File selection cancelled or failed");
            }

            // Process result
            if (filePicker != null) {
                filePicker.processSelectedFile(uri);
            }

            // Remove fragment
            try {
                getFragmentManager().beginTransaction().remove(this).commit();
            } catch (Exception e) {
                Log.e(TAG, "Error removing fragment: " + e.getMessage());
            }
        }

        super.onActivityResult(requestCode, resultCode, data);
    }
}