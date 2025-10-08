package com.elipsetech.elipse.media;
import com.elipsetech.elipse.core.SecureLogger;

import android.content.Context;
import android.util.Log;
import com.elipsetech.elipse.core.SecurityConfig;

import java.io.File;
import java.io.FileInputStream;

/**
 * Validates files for security threats
 * Created by Elipse
 */
public class FileSecurityValidator {

    private static final String TAG = "ElipseFileValidator";
    // Using SecurityConfig.MAX_FILE_SIZE

    private Context context;

    public FileSecurityValidator(Context context) {
        this.context = context;
    }

    /**
     * Validate file for security
     */
    public boolean validateFile(File file) {
        if (file == null || !file.exists()) {
            SecureLogger.e(TAG, "File does not exist");
            return false;
        }

        // Check file size
        long fileSize = file.length();
        if (fileSize > SecurityConfig.MAX_FILE_SIZE) {
            SecureLogger.e(TAG, "File too large: " + fileSize + " bytes");
            return false;
        }

        if (fileSize == 0) {
            SecureLogger.e(TAG, "File is empty");
            return false;
        }

        // Check file extension
        String fileName = file.getName().toLowerCase();
        if (hasBlockedExtension(fileName)) {
            return false;
        }

        // Validate file signature
        if (!validateFileSignature(file)) {
            return false;
        }

        SecureLogger.d(TAG, "File validation passed");
        return true;
    }

    /**
     * Check for blocked file extensions
     */
    private boolean hasBlockedExtension(String fileName) {
        String[] blockedExtensions = {
                ".exe", ".dll", ".so", ".apk", ".dex", ".jar",
                ".sh", ".bat", ".cmd", ".ps1", ".vbs", ".js",
                ".com", ".scr", ".msi", ".dmg"
        };

        for (String ext : blockedExtensions) {
            if (fileName.endsWith(ext)) {
                SecureLogger.e(TAG, "Blocked file extension detected: " + ext);
                return true;
            }
        }

        return false;
    }

    /**
     * Validate file signature (magic bytes)
     */
    private boolean validateFileSignature(File file) {
        try {
            byte[] header = new byte[8];

            try (FileInputStream fis = new FileInputStream(file)) {
                int bytesRead = fis.read(header);
                if (bytesRead < 4) {
                    return true; // File too small to check
                }
            }

            // Check for executable signatures

            // Windows executable (MZ header)
            if (header[0] == 0x4D && header[1] == 0x5A) {
                SecureLogger.e(TAG, "Windows executable detected (MZ header)");
                return false;
            }

            // Linux executable (ELF)
            if (header[0] == 0x7F && header[1] == 0x45 &&
                    header[2] == 0x4C && header[3] == 0x46) {
                SecureLogger.e(TAG, "Linux executable detected (ELF)");
                return false;
            }

            // DEX file (Android)
            if (header[0] == 0x64 && header[1] == 0x65 &&
                    header[2] == 0x78 && header[3] == 0x0A) {
                SecureLogger.e(TAG, "Android DEX file detected");
                return false;
            }

            // APK/JAR/ZIP (starts with PK)
            if (header[0] == 0x50 && header[1] == 0x4B) {
                String fileName = file.getName().toLowerCase();
                if (fileName.endsWith(".apk") || fileName.endsWith(".jar")) {
                    SecureLogger.e(TAG, "APK/JAR file detected");
                    return false;
                }
                // Allow other ZIP files (like docx, xlsx, etc.)
            }

            return true;

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error validating file signature: " + e.getMessage());
            return false;
        }
    }

    /**
     * Get MIME type from file extension
     */
    public String getMimeType(File file) {
        String name = file.getName().toLowerCase();

        if (name.endsWith(".jpg") || name.endsWith(".jpeg")) return "image/jpeg";
        if (name.endsWith(".png")) return "image/png";
        if (name.endsWith(".gif")) return "image/gif";
        if (name.endsWith(".pdf")) return "application/pdf";
        if (name.endsWith(".txt")) return "text/plain";
        if (name.endsWith(".doc")) return "application/msword";
        if (name.endsWith(".docx")) return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        if (name.endsWith(".mp4")) return "video/mp4";
        if (name.endsWith(".mp3")) return "audio/mpeg";

        return "application/octet-stream";
    }
}