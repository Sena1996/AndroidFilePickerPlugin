package com.elipsetech.elipse.media;
import com.elipsetech.elipse.core.SecureLogger;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.os.Bundle;
import android.util.Log;

/**
 * Fragment to handle camera operation results for CameraManager
 * Part of UnityServiceBridge architecture
 */
public class CameraFragment extends Fragment {

    private static final String TAG = "CameraFragment";
    
    private CameraManager cameraManager;
    private Intent cameraIntent;
    private String operationType; // "photo", "video", "scan"
    private String gameObject;
    private String callback;

    public void setCameraManager(CameraManager manager) {
        this.cameraManager = manager;
    }

    public void setCameraIntent(Intent intent) {
        this.cameraIntent = intent;
    }
    
    public void setOperationType(String type) {
        this.operationType = type;
    }
    
    public void setGameObjectAndCallback(String gameObject, String callback) {
        this.gameObject = gameObject;
        this.callback = callback;
    }

    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setRetainInstance(true);

        if (cameraIntent != null && cameraManager != null) {
            SecureLogger.d(TAG, "Starting camera activity for: " + operationType);
            
            int requestCode;
            switch (operationType) {
                case "photo":
                    requestCode = CameraManager.REQUEST_CODE_PHOTO;
                    break;
                case "video":
                    requestCode = CameraManager.REQUEST_CODE_VIDEO;
                    break;
                case "scan":
                    requestCode = CameraManager.REQUEST_CODE_SCAN;
                    break;
                default:
                    requestCode = CameraManager.REQUEST_CODE_PHOTO;
                    break;
            }
            
            startActivityForResult(cameraIntent, requestCode);
        } else {
            SecureLogger.e(TAG, "Camera intent or manager is null");
            cleanup();
        }
    }

    @Override
    public void onActivityResult(int requestCode, int resultCode, Intent data) {
        SecureLogger.d(TAG, "Camera activity result received: requestCode=" + requestCode + 
                   ", resultCode=" + resultCode + ", operationType=" + operationType);

        if (cameraManager != null) {
            // Pass result to CameraManager for processing
            cameraManager.processCameraResult(requestCode, resultCode, data, gameObject, callback);
        } else {
            SecureLogger.e(TAG, "CameraManager is null, cannot process result");
        }

        // Clean up fragment
        cleanup();
        
        super.onActivityResult(requestCode, resultCode, data);
    }

    private void cleanup() {
        try {
            if (getFragmentManager() != null) {
                getFragmentManager().beginTransaction().remove(this).commit();
            }
        } catch (Exception e) {
            SecureLogger.e(TAG, "Error removing camera fragment: " + e.getMessage());
        }
    }
}