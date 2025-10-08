package com.elipsetech.elipse.media;

import android.app.Activity;
import android.content.ClipData;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.util.Log;

import com.elipsetech.elipse.core.SecurityConfig;
import com.elipsetech.elipse.core.SecureLogger;

import org.json.JSONArray;
import org.json.JSONObject;

import java.io.File;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;

/**
 * MultipleFilePicker - Handles multiple file selection for MediaService
 * Supports selecting multiple documents, images, videos, and audio files
 * Part of UnityServiceBridge architecture
 */
public class MultipleFilePicker {

    private static final String TAG = "MultipleFilePicker";
    public static final int REQUEST_CODE_MULTIPLE = 3001;
    
    private Context applicationContext;
    private Activity currentActivity;
    private PermissionManager permissionManager;
    private FileSecurityValidator securityValidator;
    
    // Current operation context
    private String currentGameObject;
    private String currentCallback;
    private String currentOperationId;
    private int maxFiles;
    private long maxFileSize;
    
    /**
     * Constructor
     */
    public MultipleFilePicker(Context context, Activity activity) {
        this.applicationContext = context;
        this.currentActivity = activity;
        this.permissionManager = new PermissionManager(context);
        this.securityValidator = new FileSecurityValidator(context);
        
        SecureLogger.d(TAG, "MultipleFilePicker initialized successfully");
    }
    
    /**
     * Pick multiple documents/files
     */
    public void pickMultipleFiles(String gameObject, String callback, String[] mimeTypes, 
                                 int maxFiles, long maxFileSize, boolean allowMixedTypes) {
        
        currentOperationId = UUID.randomUUID().toString();
        currentGameObject = gameObject;
        currentCallback = callback;
        this.maxFiles = maxFiles;
        this.maxFileSize = maxFileSize;
        
        SecureLogger.d(TAG, "pickMultipleFiles called - GameObject: " + gameObject + 
                   ", MaxFiles: " + maxFiles + ", AllowMixed: " + allowMixedTypes);
        
        // Check permissions based on MIME types
        checkAndRequestPermissions(mimeTypes, () -> {
            try {
                // Create multiple file picker intent
                Intent intent = new Intent(Intent.ACTION_GET_CONTENT);
                
                // Set MIME type
                if (mimeTypes != null && mimeTypes.length > 0) {
                    if (mimeTypes.length == 1) {
                        intent.setType(mimeTypes[0]);
                    } else if (allowMixedTypes) {
                        intent.setType("*/*");
                        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.KITKAT) {
                            intent.putExtra(Intent.EXTRA_MIME_TYPES, mimeTypes);
                        }
                    } else {
                        intent.setType(mimeTypes[0]); // Use first MIME type if mixed not allowed
                    }
                } else {
                    intent.setType("*/*");
                }
                
                // Enable multiple selection
                intent.putExtra(Intent.EXTRA_ALLOW_MULTIPLE, true);
                intent.addCategory(Intent.CATEGORY_OPENABLE);
                
                // Add flags for better compatibility and security
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.KITKAT) {
                    intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                }
                
                // Create chooser for better UX
                Intent chooser = Intent.createChooser(intent, "Select Files (max " + maxFiles + ")");
                
                // Create fragment to handle result
                MultipleFilePickerFragment fragment = new MultipleFilePickerFragment();
                fragment.setMultipleFilePicker(this);
                fragment.setPickerIntent(chooser);
                
                currentActivity.getFragmentManager()
                        .beginTransaction()
                        .add(fragment, "MULTIPLE_PICKER_" + currentOperationId)
                        .commit();
                        
                SecureLogger.d(TAG, "Multiple file picker launched successfully");
                
            } catch (Exception e) {
                SecureLogger.e(TAG, "Failed to launch multiple file picker: " + e.getMessage(), e);
                sendErrorToMediaService(gameObject, callback, "LAUNCH_ERROR", e.getMessage());
            }
        }, (errorMessage) -> {
            sendErrorToMediaService(gameObject, callback, "PERMISSION_DENIED", errorMessage);
        });
    }
    
    /**
     * Process multiple file selection result - called by MultipleFilePickerFragment
     */
    public void processMultipleFileResult(int requestCode, int resultCode, Intent data) {
        
        SecureLogger.d(TAG, "processMultipleFileResult - RequestCode: " + requestCode + 
                   ", ResultCode: " + resultCode);
        
        if (resultCode == Activity.RESULT_OK && data != null) {
            // Process in background thread to avoid blocking UI
            new Thread(() -> {
                try {
                    List<Uri> selectedUris = new ArrayList<>();
                    
                    // Handle multiple file selection
                    if (data.getClipData() != null) {
                        // Multiple files selected via ClipData
                        ClipData clipData = data.getClipData();
                        for (int i = 0; i < clipData.getItemCount(); i++) {
                            Uri uri = clipData.getItemAt(i).getUri();
                            if (uri != null) {
                                selectedUris.add(uri);
                            }
                        }
                    } else if (data.getData() != null) {
                        // Single file selected
                        selectedUris.add(data.getData());
                    }
                    
                    SecureLogger.d(TAG, "Selected " + selectedUris.size() + " files");
                    
                    // Validate file count
                    if (selectedUris.size() > maxFiles) {
                        sendErrorToMediaService(currentGameObject, currentCallback, 
                                              "TOO_MANY_FILES", 
                                              "Selected " + selectedUris.size() + " files, maximum is " + maxFiles);
                        return;
                    }
                    
                    if (selectedUris.isEmpty()) {
                        sendErrorToMediaService(currentGameObject, currentCallback, 
                                              "NO_FILES_SELECTED", "No files were selected");
                        return;
                    }
                    
                    // Process each file
                    JSONArray resultArray = new JSONArray();
                    List<File> processedFiles = new ArrayList<>();
                    
                    for (Uri uri : selectedUris) {
                        try {
                            // Copy file to private storage
                            File copiedFile = copyFileToPrivateStorage(uri);
                            
                            // Validate file for security threats
                            if (!securityValidator.validateFile(copiedFile)) {
                                copiedFile.delete();
                                SecureLogger.w(TAG, "File validation failed for selected file");
                                continue; // Skip this file but continue with others
                            }
                            
                            processedFiles.add(copiedFile);
                            
                        } catch (Exception e) {
                            SecureLogger.e(TAG, "Error processing selected file: " + e.getMessage());
                            // Continue with other files
                        }
                    }
                    
                    // Check if we have any valid files
                    if (processedFiles.isEmpty()) {
                        sendErrorToMediaService(currentGameObject, currentCallback, 
                                              "ALL_FILES_INVALID", "All selected files failed validation");
                        return;
                    }
                    
                    // Generate results for valid files
                    for (File file : processedFiles) {
                        try {
                            JSONObject fileData = new JSONObject();
                            fileData.put("path", file.getAbsolutePath());
                            fileData.put("name", file.getName());
                            fileData.put("size", file.length());
                            fileData.put("source", "picker");
                            
                            resultArray.put(fileData);
                            
                        } catch (Exception e) {
                            SecureLogger.e(TAG, "Error creating result data for: " + file.getName());
                        }
                    }
                    
                    // Send results to Unity
                    sendMultipleResultsToMediaService(currentGameObject, currentCallback, resultArray);
                    
                } catch (Exception e) {
                    SecureLogger.e(TAG, "Error processing multiple file results: " + e.getMessage(), e);
                    sendErrorToMediaService(currentGameObject, currentCallback, 
                                          "PROCESSING_ERROR", e.getMessage());
                }
            }).start();
            
        } else {
            SecureLogger.d(TAG, "Multiple file selection cancelled by user");
            sendErrorToMediaService(currentGameObject, currentCallback, 
                                  "CANCELLED", "User cancelled file selection");
        }
    }
    
    /**
     * Copy file to private storage with unique naming
     */
    private File copyFileToPrivateStorage(Uri uri) throws Exception {
        // Create private directory for multiple files
        File privateDir = new File(applicationContext.getFilesDir(), "multiple_files");
        if (!privateDir.exists()) {
            privateDir.mkdirs();
        }
        
        // Generate unique filename with timestamp and random component
        String fileName = "multi_" + System.currentTimeMillis() + "_" + 
                          UUID.randomUUID().toString().substring(0, 8);
        File destFile = new File(privateDir, fileName);
        
        // Copy file with size validation
        try (java.io.InputStream input = applicationContext.getContentResolver().openInputStream(uri);
             java.io.FileOutputStream output = new java.io.FileOutputStream(destFile)) {
             
            if (input == null) {
                throw new Exception("Cannot open input stream for selected file");
            }
            
            byte[] buffer = new byte[8192];
            int bytesRead;
            long totalBytes = 0;
            
            while ((bytesRead = input.read(buffer)) != -1) {
                totalBytes += bytesRead;
                
                // Check against maximum file size
                if (totalBytes > maxFileSize) {
                    destFile.delete();
                    throw new Exception("File exceeds maximum size of " + 
                                      (maxFileSize / 1024 / 1024) + "MB");
                }
                
                output.write(buffer, 0, bytesRead);
            }
            
            output.flush();
        }
        
        SecureLogger.d(TAG, "File copied to private storage (Size: " + destFile.length() + " bytes)");
        
        return destFile;
    }
    
    /**
     * Check and request permissions based on MIME types
     */
    private void checkAndRequestPermissions(String[] mimeTypes, Runnable onGranted, 
                                          java.util.function.Consumer<String> onDenied) {
        
        if (mimeTypes == null || mimeTypes.length == 0) {
            // No specific permissions needed for generic files with SAF
            onGranted.run();
            return;
        }
        
        // Check if any MIME type requires media permissions (Android 13+)
        boolean needsImagePermission = false;
        boolean needsVideoPermission = false;
        boolean needsAudioPermission = false;
        
        for (String mimeType : mimeTypes) {
            if (mimeType != null) {
                if (mimeType.startsWith("image/")) {
                    needsImagePermission = true;
                } else if (mimeType.startsWith("video/")) {
                    needsVideoPermission = true;
                } else if (mimeType.startsWith("audio/")) {
                    needsAudioPermission = true;
                }
            }
        }
        
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
            // For Android 13+, request specific media permissions
            requestMediaPermissions(needsImagePermission, needsVideoPermission, needsAudioPermission, 
                                  onGranted, onDenied);
        } else {
            // For Android 12 and below, use READ_EXTERNAL_STORAGE
            permissionManager.requestPermission(
                "android.permission.READ_EXTERNAL_STORAGE",
                "This app needs permission to access your files for multiple selection.",
                granted -> {
                    if (granted) {
                        onGranted.run();
                    } else {
                        onDenied.accept("Storage permission was denied");
                    }
                }
            );
        }
    }
    
    /**
     * Request media permissions for Android 13+
     */
    private void requestMediaPermissions(boolean needsImage, boolean needsVideo, boolean needsAudio,
                                       Runnable onGranted, java.util.function.Consumer<String> onDenied) {
        
        if (!needsImage && !needsVideo && !needsAudio) {
            // No media permissions needed
            onGranted.run();
            return;
        }
        
        // Request the first needed permission
        String permission = null;
        String description = null;
        
        if (needsImage) {
            permission = "android.permission.READ_MEDIA_IMAGES";
            description = "This app needs permission to access your images for multiple selection.";
        } else if (needsVideo) {
            permission = "android.permission.READ_MEDIA_VIDEO";
            description = "This app needs permission to access your videos for multiple selection.";
        } else if (needsAudio) {
            permission = "android.permission.READ_MEDIA_AUDIO";
            description = "This app needs permission to access your audio files for multiple selection.";
        }
        
        if (permission != null) {
            permissionManager.requestPermission(permission, description, granted -> {
                if (granted) {
                    onGranted.run();
                } else {
                    onDenied.accept("Media permission was denied");
                }
            });
        } else {
            onGranted.run();
        }
    }
    
    /**
     * Send multiple file results to MediaService
     */
    private void sendMultipleResultsToMediaService(String gameObject, String callback, JSONArray results) {
        try {
            // Use MediaServiceBridge to send results
            MediaServiceBridge bridge = MediaServiceBridge.getInstance();
            bridge.sendMultipleFileResults(gameObject, callback, results);
            
        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to send multiple file results: " + e.getMessage(), e);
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
            File privateDir = new File(applicationContext.getFilesDir(), "multiple_files");
            if (privateDir.exists()) {
                File[] files = privateDir.listFiles();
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
                    
                    SecureLogger.d(TAG, "Deleted " + deletedCount + " old multiple files");
                }
            }
        } catch (Exception e) {
            SecureLogger.e(TAG, "Multiple file cleanup failed: " + e.getMessage(), e);
        }
    }
}