package com.elipsetech.elipse.core;
import com.elipsetech.elipse.core.SecureLogger;

/**
 * Security configuration constants
 * Created by Elipse
 */
public class SecurityConfig {

    // Maximum file size (100MB)
    public static final long MAX_FILE_SIZE = 100L * 1024L * 1024L;

    // Temporary file retention time (1 hour for privacy compliance)
    public static final long FILE_RETENTION_TIME = 1L * 60L * 60L * 1000L;
    
    // Android 14+ security enhancements
    public static final boolean ENFORCE_ANDROID_14_SECURITY = true;
    public static final boolean USE_PARTIAL_MEDIA_ACCESS = true; // Android 14+ selective media access
    public static final boolean ENABLE_FOREGROUND_SERVICE_RESTRICTIONS = true;

    // Allowed MIME types for upload
    public static final String[] ALLOWED_MIME_TYPES = {
            "image/jpeg",
            "image/png",
            "image/gif",
            "image/webp",
            "video/mp4",
            "video/mpeg",
            "audio/mpeg",
            "audio/wav",
            "application/pdf",
            "text/plain",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.ms-excel",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
    };

    // Blocked file extensions
    public static final String[] BLOCKED_EXTENSIONS = {
            ".exe", ".dll", ".so", ".apk", ".dex", ".jar",
            ".sh", ".bat", ".cmd", ".ps1", ".vbs", ".js",
            ".com", ".scr", ".msi", ".dmg", ".app"
    };

    // Privacy and data protection
    public static final boolean ENABLE_DEBUG_LOGGING = false; // MUST be false for production
    public static final boolean ENABLE_FILE_PATH_LOGGING = false; // Privacy protection
    public static final boolean ENABLE_URI_LOGGING = false; // Privacy protection
    public static final boolean ENABLE_CREDENTIAL_LOGGING = false; // CRITICAL: Never log credentials
    public static final boolean ENABLE_TOKEN_LOGGING = false; // CRITICAL: Never log auth tokens
    
    // App configuration
    public static final String APP_NAME = "UnityServiceBridge";
    public static final String APP_VERSION = "1.0.0";
    
    // Google Play policy compliance flags
    public static final boolean GDPR_COMPLIANT = true;
    public static final boolean COPPA_COMPLIANT = true;
    public static final boolean NO_NETWORK_ACCESS = true; // This plugin does NOT access network
}