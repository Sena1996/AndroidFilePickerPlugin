package com.elipsetech.elipse.media;
import com.elipsetech.elipse.core.SecureLogger;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.os.Environment;
import android.provider.MediaStore;
import android.util.Log;
import androidx.core.content.FileProvider;

import com.elipsetech.elipse.core.SecurityConfig;

import java.io.File;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;
import java.util.UUID;

/**
 * CameraManager - Handles camera operations for MediaService
 * Supports photo capture, video recording, and document scanning
 * Part of UnityServiceBridge architecture
 */
public class CameraManager {

    private static final String TAG = "CameraManager";
    
    // Request codes for different camera operations
    public static final int REQUEST_CODE_PHOTO = 2001;
    public static final int REQUEST_CODE_VIDEO = 2002;
    public static final int REQUEST_CODE_SCAN = 2003;
    
    private Context applicationContext;
    private Activity currentActivity;
    private PermissionManager permissionManager;
    
    // Current operation context
    private Uri currentPhotoUri;
    private Uri currentVideoUri;
    private File currentOutputFile;
    private String currentOperationId;
    
    /**
     * Constructor
     */
    public CameraManager(Context context, Activity activity) {
        this.applicationContext = context;
        this.currentActivity = activity;
        this.permissionManager = new PermissionManager(context);
        
        SecureLogger.d(TAG, "CameraManager initialized successfully");
    }
    
    /**
     * Capture photo using device camera
     */
    public void capturePhoto(String gameObject, String callback, String photoQuality, 
                           String cameraFacing, boolean saveToGallery) {
        
        currentOperationId = UUID.randomUUID().toString();
        
        SecureLogger.d(TAG, "capturePhoto called - Quality: " + photoQuality + 
                   ", Camera: " + cameraFacing + ", SaveToGallery: " + saveToGallery);
        
        // Check camera permission first
        checkCameraPermission(() -> {
            try {
                // Create output file
                currentOutputFile = createImageFile(saveToGallery);
                
                // Create URI for the file
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.N) {
                    currentPhotoUri = FileProvider.getUriForFile(
                        applicationContext,
                        applicationContext.getPackageName() + ".fileprovider",
                        currentOutputFile
                    );
                } else {
                    currentPhotoUri = Uri.fromFile(currentOutputFile);
                }
                
                // Create camera intent
                Intent cameraIntent = new Intent(MediaStore.ACTION_IMAGE_CAPTURE);
                cameraIntent.putExtra(MediaStore.EXTRA_OUTPUT, currentPhotoUri);
                
                // Add camera facing preference (if supported)
                if ("front".equalsIgnoreCase(cameraFacing)) {
                    cameraIntent.putExtra("android.intent.extras.CAMERA_FACING", 
                                        android.hardware.Camera.CameraInfo.CAMERA_FACING_FRONT);
                }
                
                // Add quality settings
                if ("high".equalsIgnoreCase(photoQuality) || "original".equalsIgnoreCase(photoQuality)) {
                    cameraIntent.putExtra(MediaStore.EXTRA_VIDEO_QUALITY, 1);
                } else {
                    cameraIntent.putExtra(MediaStore.EXTRA_VIDEO_QUALITY, 0);
                }
                
                // Grant URI permissions
                cameraIntent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                cameraIntent.addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
                
                // Create fragment to handle result
                CameraFragment fragment = new CameraFragment();
                fragment.setCameraManager(this);
                fragment.setCameraIntent(cameraIntent);
                fragment.setOperationType("photo");
                fragment.setGameObjectAndCallback(gameObject, callback);
                
                currentActivity.getFragmentManager()
                        .beginTransaction()
                        .add(fragment, "CAMERA_PHOTO_" + currentOperationId)
                        .commit();
                        
                SecureLogger.d(TAG, "Photo capture intent launched successfully");
                
            } catch (Exception e) {
                SecureLogger.e(TAG, "Failed to launch photo capture: " + e.getMessage(), e);
                sendErrorToMediaService(gameObject, callback, "CAMERA_LAUNCH_ERROR", e.getMessage());
            }
        }, (errorMessage) -> {
            sendErrorToMediaService(gameObject, callback, "CAMERA_PERMISSION_DENIED", errorMessage);
        });
    }
    
    /**
     * Capture video using device camera
     */
    public void captureVideo(String gameObject, String callback, String videoQuality, 
                           String cameraFacing, int maxDurationSeconds, boolean saveToGallery) {
        
        currentOperationId = UUID.randomUUID().toString();
        
        SecureLogger.d(TAG, "captureVideo called - Quality: " + videoQuality + 
                   ", Duration: " + maxDurationSeconds + "s, SaveToGallery: " + saveToGallery);
        
        // Check camera and audio permissions
        checkVideoPermissions(() -> {
            try {
                // Create output file
                currentOutputFile = createVideoFile(saveToGallery);
                
                // Create URI for the file
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.N) {
                    currentVideoUri = FileProvider.getUriForFile(
                        applicationContext,
                        applicationContext.getPackageName() + ".fileprovider",
                        currentOutputFile
                    );
                } else {
                    currentVideoUri = Uri.fromFile(currentOutputFile);
                }
                
                // Create video capture intent
                Intent videoIntent = new Intent(MediaStore.ACTION_VIDEO_CAPTURE);
                videoIntent.putExtra(MediaStore.EXTRA_OUTPUT, currentVideoUri);
                
                // Set quality
                int qualityValue = getVideoQualityValue(videoQuality);
                videoIntent.putExtra(MediaStore.EXTRA_VIDEO_QUALITY, qualityValue);
                
                // Set duration limit
                if (maxDurationSeconds > 0) {
                    videoIntent.putExtra(MediaStore.EXTRA_DURATION_LIMIT, maxDurationSeconds);
                }
                
                // Add camera facing preference
                if ("front".equalsIgnoreCase(cameraFacing)) {
                    videoIntent.putExtra("android.intent.extras.CAMERA_FACING", 
                                       android.hardware.Camera.CameraInfo.CAMERA_FACING_FRONT);
                }
                
                // Grant URI permissions
                videoIntent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                videoIntent.addFlags(Intent.FLAG_GRANT_WRITE_URI_PERMISSION);
                
                // Create fragment to handle result
                CameraFragment fragment = new CameraFragment();
                fragment.setCameraManager(this);
                fragment.setCameraIntent(videoIntent);
                fragment.setOperationType("video");
                fragment.setGameObjectAndCallback(gameObject, callback);
                
                currentActivity.getFragmentManager()
                        .beginTransaction()
                        .add(fragment, "CAMERA_VIDEO_" + currentOperationId)
                        .commit();
                        
                SecureLogger.d(TAG, "Video capture intent launched successfully");
                
            } catch (Exception e) {
                SecureLogger.e(TAG, "Failed to launch video capture: " + e.getMessage(), e);
                sendErrorToMediaService(gameObject, callback, "CAMERA_LAUNCH_ERROR", e.getMessage());
            }
        }, (errorMessage) -> {
            sendErrorToMediaService(gameObject, callback, "CAMERA_PERMISSION_DENIED", errorMessage);
        });
    }
    
    /**
     * Process camera result - called by CameraFragment
     */
    public void processCameraResult(int requestCode, int resultCode, Intent data, 
                                  String gameObject, String callback) {
        
        SecureLogger.d(TAG, "processCameraResult - RequestCode: " + requestCode + 
                   ", ResultCode: " + resultCode);
        
        if (resultCode == Activity.RESULT_OK) {
            try {
                File resultFile = null;
                
                if (requestCode == REQUEST_CODE_PHOTO && currentOutputFile != null) {
                    resultFile = currentOutputFile;
                } else if (requestCode == REQUEST_CODE_VIDEO && currentOutputFile != null) {
                    resultFile = currentOutputFile;
                }
                
                if (resultFile != null && resultFile.exists()) {
                    sendSuccessToMediaService(gameObject, callback, resultFile);
                } else {
                    sendErrorToMediaService(gameObject, callback, "FILE_NOT_FOUND", 
                                          "Camera output file not found");
                }
                
            } catch (Exception e) {
                SecureLogger.e(TAG, "Error processing camera result: " + e.getMessage(), e);
                sendErrorToMediaService(gameObject, callback, "PROCESSING_ERROR", e.getMessage());
            }
        } else {
            SecureLogger.d(TAG, "Camera operation cancelled by user");
            sendErrorToMediaService(gameObject, callback, "CANCELLED", "User cancelled camera operation");
        }
        
        // Cleanup
        currentPhotoUri = null;
        currentVideoUri = null;
        currentOutputFile = null;
    }
    
    /**
     * Create image file for photo capture
     */
    private File createImageFile(boolean saveToGallery) throws Exception {
        String timestamp = new SimpleDateFormat("yyyyMMdd_HHmmss", Locale.getDefault()).format(new Date());
        String fileName = "PHOTO_" + timestamp + "_" + UUID.randomUUID().toString().substring(0, 8);
        
        File storageDir;
        if (saveToGallery && Build.VERSION.SDK_INT < Build.VERSION_CODES.Q) {
            // Save to public Pictures directory (requires WRITE_EXTERNAL_STORAGE permission)
            storageDir = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_PICTURES);
            storageDir = new File(storageDir, SecurityConfig.APP_NAME);
        } else {
            // Save to app's private directory
            storageDir = new File(applicationContext.getFilesDir(), "camera_photos");
        }
        
        if (!storageDir.exists()) {
            storageDir.mkdirs();
        }
        
        return new File(storageDir, fileName + ".jpg");
    }
    
    /**
     * Create video file for video capture
     */
    private File createVideoFile(boolean saveToGallery) throws Exception {
        String timestamp = new SimpleDateFormat("yyyyMMdd_HHmmss", Locale.getDefault()).format(new Date());
        String fileName = "VIDEO_" + timestamp + "_" + UUID.randomUUID().toString().substring(0, 8);
        
        File storageDir;
        if (saveToGallery && Build.VERSION.SDK_INT < Build.VERSION_CODES.Q) {
            // Save to public Movies directory
            storageDir = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_MOVIES);
            storageDir = new File(storageDir, SecurityConfig.APP_NAME);
        } else {
            // Save to app's private directory
            storageDir = new File(applicationContext.getFilesDir(), "camera_videos");
        }
        
        if (!storageDir.exists()) {
            storageDir.mkdirs();
        }
        
        return new File(storageDir, fileName + ".mp4");
    }
    
    /**
     * Check camera permission
     */
    private void checkCameraPermission(Runnable onGranted, java.util.function.Consumer<String> onDenied) {
        permissionManager.requestPermission(
            "android.permission.CAMERA",
            "Camera permission is required to take photos",
            granted -> {
                if (granted) {
                    onGranted.run();
                } else {
                    onDenied.accept("Camera permission was denied");
                }
            }
        );
    }
    
    /**
     * Check video permissions (camera + audio)
     */
    private void checkVideoPermissions(Runnable onGranted, java.util.function.Consumer<String> onDenied) {
        // First check camera permission
        permissionManager.requestPermission(
            "android.permission.CAMERA",
            "Camera permission is required to record videos",
            cameraGranted -> {
                if (cameraGranted) {
                    // Then check audio permission
                    permissionManager.requestPermission(
                        "android.permission.RECORD_AUDIO",
                        "Microphone permission is required to record videos with audio",
                        audioGranted -> {
                            if (audioGranted) {
                                onGranted.run();
                            } else {
                                onDenied.accept("Microphone permission was denied");
                            }
                        }
                    );
                } else {
                    onDenied.accept("Camera permission was denied");
                }
            }
        );
    }
    
    /**
     * Convert video quality string to integer value
     */
    private int getVideoQualityValue(String quality) {
        switch (quality.toLowerCase()) {
            case "low": return 0;
            case "sd": return 0;
            case "hd": return 1;
            case "fullhd": return 1;
            case "uhd": return 1;
            default: return 1; // Default to high quality
        }
    }
    
    /**
     * Send success result to MediaService
     */
    private void sendSuccessToMediaService(String gameObject, String callback, File file) {
        try {
            // Use MediaServiceBridge to send result
            MediaServiceBridge bridge = MediaServiceBridge.getInstance();
            bridge.sendCameraResult(gameObject, callback, file);
            
        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to send success result: " + e.getMessage(), e);
        }
    }
    
    /**
     * Send error result to MediaService
     */
    private void sendErrorToMediaService(String gameObject, String callback, String errorCode, String errorMessage) {
        try {
            // Use MediaServiceBridge to send error
            MediaServiceBridge bridge = MediaServiceBridge.getInstance();
            bridge.sendCameraError(gameObject, callback, errorCode, errorMessage);
            
        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to send error result: " + e.getMessage(), e);
        }
    }
    
    /**
     * Cleanup temporary files
     */
    public void cleanup() {
        try {
            // Clean up photo directory
            File photoDir = new File(applicationContext.getFilesDir(), "camera_photos");
            cleanupDirectory(photoDir);
            
            // Clean up video directory
            File videoDir = new File(applicationContext.getFilesDir(), "camera_videos");
            cleanupDirectory(videoDir);
            
            SecureLogger.d(TAG, "Camera files cleanup completed");
            
        } catch (Exception e) {
            SecureLogger.e(TAG, "Camera cleanup failed: " + e.getMessage(), e);
        }
    }
    
    /**
     * Clean up directory contents
     */
    private void cleanupDirectory(File directory) {
        if (directory.exists() && directory.isDirectory()) {
            File[] files = directory.listFiles();
            if (files != null) {
                long currentTime = System.currentTimeMillis();
                int deletedCount = 0;
                
                for (File file : files) {
                    // Delete files older than retention time
                    if (currentTime - file.lastModified() > SecurityConfig.FILE_RETENTION_TIME) {
                        if (file.delete()) {
                            deletedCount++;
                        }
                    }
                }
                
                SecureLogger.d(TAG, "Deleted " + deletedCount + " old camera files from " + directory.getName());
            }
        }
    }
}