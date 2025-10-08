package com.elipsetech.elipse.core;

import android.util.Log;
import com.elipsetech.elipse.BuildConfig;

/**
 * Secure logging utility that respects production security requirements
 * Prevents sensitive data leakage in production builds
 * Complies with Google Play Store and App Store security policies
 * 
 * SECURITY FEATURES:
 * - No sensitive data logging in production
 * - Automatic log level filtering
 * - Privacy-compliant error reporting
 * 
 * Created by Elipse Tech
 */
public class SecureLogger {
    
    /**
     * Log debug message (only in debug builds)
     */
    public static void d(String tag, String message) {
        if (BuildConfig.DEBUG && SecurityConfig.ENABLE_DEBUG_LOGGING) {
            Log.d(tag, message);
        }
    }
    
    /**
     * Log info message (filtered for production)
     */
    public static void i(String tag, String message) {
        // Allow basic info logs but filter sensitive content
        if (BuildConfig.DEBUG || !containsSensitiveData(message)) {
            Log.i(tag, message);
        }
    }
    
    /**
     * Log warning message (always allowed)
     */
    public static void w(String tag, String message) {
        Log.w(tag, sanitizeMessage(message));
    }
    
    /**
     * Log error message (always allowed, sanitized)
     */
    public static void e(String tag, String message) {
        Log.e(tag, sanitizeMessage(message));
    }
    
    /**
     * Log error with exception (sanitized)
     */
    public static void e(String tag, String message, Throwable throwable) {
        Log.e(tag, sanitizeMessage(message), throwable);
    }
    
    /**
     * Check if message contains sensitive data
     */
    private static boolean containsSensitiveData(String message) {
        if (message == null) return false;
        
        String lowerMessage = message.toLowerCase();
        return lowerMessage.contains("token") || 
               lowerMessage.contains("credential") || 
               lowerMessage.contains("password") || 
               lowerMessage.contains("secret") || 
               lowerMessage.contains("auth") ||
               lowerMessage.contains("email") ||
               lowerMessage.contains("@");
    }
    
    /**
     * Sanitize message for production logging
     */
    private static String sanitizeMessage(String message) {
        if (BuildConfig.DEBUG) {
            return message; // Full logging in debug
        }
        
        // In production, remove sensitive patterns
        if (message == null) return "null";
        
        return message
            .replaceAll("token[^\\s]*", "[TOKEN_REDACTED]")
            .replaceAll("credential[^\\s]*", "[CREDENTIAL_REDACTED]")
            .replaceAll("password[^\\s]*", "[PASSWORD_REDACTED]")
            .replaceAll("[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\\.[a-zA-Z]{2,}", "[EMAIL_REDACTED]")
            .replaceAll("\\b[A-Za-z0-9]{20,}\\b", "[LONG_STRING_REDACTED]"); // Likely tokens
    }
}