package com.elipseTechnology.sena.devApp.template.utils.filepicker;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.os.Build;
import android.util.Log;

import com.unity3d.player.UnityPlayer;
import com.elipseTechnology.sena.devApp.template.utils.core.CryptoManager;

import org.json.JSONObject;

import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;
import java.util.UUID;

/**
 * Main file picker class for Unity integration
 * Created by Elipse for AndroidFilePickerPlugin
 */
public class SecureFilePicker {

    private static final String TAG = "ElipseFilePicker";
    private static volatile SecureFilePicker instance;

    // Core components
    private Activity currentActivity;
    private Context applicationContext;
    private PermissionManager permissionManager;
    private FileSecurityValidator securityValidator;
    private CryptoManager cryptoManager;

    // Callback information
    private String currentGameObject;
    private String currentCallback;
    private String currentOperationId;

    // Constants
    private static final int MAX_FILE_SIZE = 100 * 1024 * 1024; // 100MB

    /**
     * Get singleton instance
     */
    public static SecureFilePicker getInstance() {
        if (instance == null) {
            synchronized (SecureFilePicker.class) {
                if (instance == null) {
                    instance = new SecureFilePicker();
                }
            }
        }
        return instance;
    }

    /**
     * Private constructor
     */
    private SecureFilePicker() {
        initialize();
    }

    /**
     * Initialize components
     */
    private void initialize() {
        try {
            currentActivity = UnityPlayer.currentActivity;
            applicationContext = currentActivity.getApplicationContext();

            // Initialize managers
            permissionManager = new PermissionManager(applicationContext);
            securityValidator = new FileSecurityValidator(applicationContext);
            cryptoManager = new CryptoManager(applicationContext);

            Log.d(TAG, "Elipse FilePicker initialized successfully");

        } catch (Exception e) {
            Log.e(TAG, "Failed to initialize: " + e.getMessage());
        }
    }

    /**
     * Main entry point from Unity
     */
    public void pickFile(String gameObject, String callback, String mimeType) {
        Log.d(TAG, "pickFile called - GameObject: " + gameObject);

        this.currentGameObject = gameObject;
        this.currentCallback = callback;
        this.currentOperationId = UUID.randomUUID().toString();

        // Check and request permissions based on API level
        checkAndRequestPermissions(mimeType);
    }

    /**
     * Check and request necessary permissions
     */
    private void checkAndRequestPermissions(String mimeType) {
        // For Android 13+ (API 33), use granular permissions
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
            String permission = null;

            if (mimeType != null && mimeType.startsWith("image/")) {
                permission = "android.permission.READ_MEDIA_IMAGES";
            } else if (mimeType != null && mimeType.startsWith("video/")) {
                permission = "android.permission.READ_MEDIA_VIDEO";
            } else if (mimeType != null && mimeType.startsWith("audio/")) {
                permission = "android.permission.READ_MEDIA_AUDIO";
            } else {
                // For documents, no special permission needed with SAF
                launchFilePicker(mimeType);
                return;
            }

            if (permission != null) {
                permissionManager.requestPermission(
                        permission,
                        "This app needs permission to access your media files for upload.",
                        granted -> {
                            if (granted) {
                                launchFilePicker(mimeType);
                            } else {
                                sendErrorToUnity("PERMISSION_DENIED", "Media permission was denied");
                            }
                        }
                );
            }
        } else {
            // For Android 12 and below, use READ_EXTERNAL_STORAGE
            permissionManager.requestPermission(
                    "android.permission.READ_EXTERNAL_STORAGE",
                    "This app needs permission to access your files for secure upload.",
                    granted -> {
                        if (granted) {
                            launchFilePicker(mimeType);
                        } else {
                            sendErrorToUnity("PERMISSION_DENIED", "Storage permission was denied");
                        }
                    }
            );
        }
    }

    /**
     * Launch the actual file picker
     */
    private void launchFilePicker(String mimeType) {
        currentActivity.runOnUiThread(() -> {
            try {
                Intent intent = new Intent(Intent.ACTION_GET_CONTENT);
                intent.setType(mimeType != null && !mimeType.isEmpty() ? mimeType : "*/*");
                intent.addCategory(Intent.CATEGORY_OPENABLE);

                // Add flags for better compatibility
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.KITKAT) {
                    intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
                }

                // Create chooser
                Intent chooser = Intent.createChooser(intent, "Select File");

                // Create fragment to handle result
                FilePickerFragment fragment = new FilePickerFragment();
                fragment.setFilePicker(this);
                fragment.setIntent(chooser);

                currentActivity.getFragmentManager()
                        .beginTransaction()
                        .add(fragment, "PICKER_" + currentOperationId)
                        .commit();

            } catch (Exception e) {
                Log.e(TAG, "Failed to launch picker: " + e.getMessage());
                sendErrorToUnity("LAUNCH_ERROR", e.getMessage());
            }
        });
    }

    /**
     * Process selected file
     */
    public void processSelectedFile(Uri uri) {
        if (uri == null) {
            sendResultToUnity("CANCELLED", null);
            return;
        }

        // Process in background thread
        new Thread(() -> {
            try {
                // Copy file to app's private directory
                File copiedFile = copyFileToPrivateStorage(uri);

                // Validate file
                if (!securityValidator.validateFile(copiedFile)) {
                    copiedFile.delete();
                    sendErrorToUnity("VALIDATION_FAILED", "File validation failed for security reasons");
                    return;
                }

                // Get file hash
                String fileHash = cryptoManager.computeFileHash(copiedFile);

                // Prepare result
                JSONObject result = new JSONObject();
                result.put("success", true);
                result.put("path", copiedFile.getAbsolutePath());
                result.put("name", copiedFile.getName());
                result.put("size", copiedFile.length());
                result.put("hash", fileHash);

                sendResultToUnity("SUCCESS", result.toString());

            } catch (Exception e) {
                Log.e(TAG, "Error processing file: " + e.getMessage());
                sendErrorToUnity("PROCESSING_ERROR", e.getMessage());
            }
        }).start();
    }

    /**
     * Copy file to private storage
     */
    private File copyFileToPrivateStorage(Uri uri) throws Exception {
        // Create private directory
        File privateDir = new File(applicationContext.getFilesDir(), "elipse_picked_files");
        if (!privateDir.exists()) {
            privateDir.mkdirs();
        }

        // Generate unique filename
        String fileName = "file_" + System.currentTimeMillis() + "_" + UUID.randomUUID().toString().substring(0, 8);
        File destFile = new File(privateDir, fileName);

        // Copy file
        try (InputStream input = applicationContext.getContentResolver().openInputStream(uri);
             FileOutputStream output = new FileOutputStream(destFile)) {

            if (input == null) {
                throw new Exception("Cannot open input stream");
            }

            byte[] buffer = new byte[8192];
            int bytesRead;
            long totalBytes = 0;

            while ((bytesRead = input.read(buffer)) != -1) {
                totalBytes += bytesRead;

                // Check file size
                if (totalBytes > MAX_FILE_SIZE) {
                    destFile.delete();
                    throw new Exception("File exceeds maximum size of 100MB");
                }

                output.write(buffer, 0, bytesRead);
            }

            output.flush();
        }

        return destFile;
    }

    /**
     * Send result to Unity
     */
    private void sendResultToUnity(String status, String data) {
        try {
            JSONObject response = new JSONObject();
            response.put("status", status);
            if (data != null) {
                response.put("data", data);
            }
            response.put("timestamp", System.currentTimeMillis());

            final String jsonResponse = response.toString();

            currentActivity.runOnUiThread(() -> {
                UnityPlayer.UnitySendMessage(
                        currentGameObject,
                        currentCallback,
                        jsonResponse
                );
            });

            Log.d(TAG, "Sent result to Unity: " + status);

        } catch (Exception e) {
            Log.e(TAG, "Failed to send result: " + e.getMessage());
        }
    }

    /**
     * Send error to Unity
     */
    private void sendErrorToUnity(String errorCode, String errorMessage) {
        try {
            JSONObject error = new JSONObject();
            error.put("errorCode", errorCode);
            error.put("errorMessage", errorMessage);

            sendResultToUnity("ERROR", error.toString());

        } catch (Exception e) {
            Log.e(TAG, "Failed to send error: " + e.getMessage());
        }
    }

    /**
     * Clean up temporary files
     */
    public void cleanup() {
        try {
            File privateDir = new File(applicationContext.getFilesDir(), "elipse_picked_files");
            if (privateDir.exists()) {
                File[] files = privateDir.listFiles();
                if (files != null) {
                    for (File file : files) {
                        file.delete();
                    }
                }
            }
            Log.d(TAG, "Cleanup completed");
        } catch (Exception e) {
            Log.e(TAG, "Cleanup failed: " + e.getMessage());
        }
    }
}