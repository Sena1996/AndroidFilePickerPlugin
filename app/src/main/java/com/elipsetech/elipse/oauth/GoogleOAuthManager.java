package com.elipsetech.elipse.oauth;

import android.app.Activity;
import android.content.Context;
import android.content.Intent;
import android.net.Uri;
import android.util.Log;
import androidx.browser.customtabs.CustomTabsIntent;
import com.unity3d.player.UnityPlayer;
import java.security.SecureRandom;
import java.util.Base64;

/**
 * Google OAuth Manager for Unity Plugin
 * Handles OAuth 2.0 flow using Chrome Custom Tabs
 * Follows RFC 8252 and Google's security requirements
 */
public class GoogleOAuthManager {
    private static final String TAG = "GoogleOAuthManager";
    private static GoogleOAuthManager instance;
    
    // OAuth 2.0 configuration
    private static final String GOOGLE_AUTH_URL = "https://accounts.google.com/o/oauth2/v2/auth";
    private static final String REDIRECT_URI = "com.elipsetech.elipse://oauth2callback";
    
    // These will be set by Unity when initializing
    private String clientId;
    private String[] scopes;
    private Activity currentActivity;
    private String state; // CSRF protection
    
    private GoogleOAuthManager() {
        this.currentActivity = UnityPlayer.currentActivity;
    }
    
    public static GoogleOAuthManager getInstance() {
        if (instance == null) {
            instance = new GoogleOAuthManager();
        }
        return instance;
    }
    
    /**
     * Initialize OAuth manager with client configuration
     * @param clientId Google OAuth client ID
     * @param scopes OAuth scopes (e.g., ["openid", "profile", "email"])
     */
    public void initialize(String clientId, String[] scopes) {
        this.clientId = clientId;
        this.scopes = scopes;
        Log.d(TAG, "GoogleOAuthManager initialized");
    }
    
    /**
     * Start Google OAuth flow using Chrome Custom Tabs
     * This is the main entry point called from Unity
     */
    public void startGoogleAuth() {
        if (currentActivity == null) {
            Log.e(TAG, "No current activity available");
            sendErrorToUnity("No activity available for OAuth");
            return;
        }
        
        if (clientId == null || clientId.isEmpty()) {
            Log.e(TAG, "OAuth client ID not configured");
            sendErrorToUnity("OAuth client ID not configured");
            return;
        }
        
        try {
            // Generate state for CSRF protection
            state = generateSecureState();
            
            // Build OAuth URL
            String authUrl = buildAuthUrl();
            Log.d(TAG, "Starting OAuth with Custom Tabs");
            
            // Launch Chrome Custom Tabs
            launchCustomTabs(authUrl);
            
        } catch (Exception e) {
            Log.e(TAG, "Error starting OAuth flow", e);
            sendErrorToUnity("Failed to start OAuth: " + e.getMessage());
        }
    }
    
    /**
     * Build the Google OAuth authorization URL
     */
    private String buildAuthUrl() {
        Uri.Builder uriBuilder = Uri.parse(GOOGLE_AUTH_URL).buildUpon()
                .appendQueryParameter("client_id", clientId)
                .appendQueryParameter("redirect_uri", REDIRECT_URI)
                .appendQueryParameter("response_type", "code")
                .appendQueryParameter("state", state)
                .appendQueryParameter("access_type", "offline")
                .appendQueryParameter("prompt", "consent");
        
        // Add scopes
        if (scopes != null && scopes.length > 0) {
            String scopeString = String.join(" ", scopes);
            uriBuilder.appendQueryParameter("scope", scopeString);
        } else {
            // Default scopes for basic profile
            uriBuilder.appendQueryParameter("scope", "openid profile email");
        }
        
        return uriBuilder.build().toString();
    }
    
    /**
     * Launch Chrome Custom Tabs with the OAuth URL
     */
    private void launchCustomTabs(String authUrl) {
        try {
            CustomTabsIntent.Builder builder = new CustomTabsIntent.Builder();
            
            // Configure Custom Tabs appearance
            builder.setShowTitle(true);
            builder.setStartAnimations(currentActivity, android.R.anim.slide_in_left, android.R.anim.slide_out_right);
            builder.setExitAnimations(currentActivity, android.R.anim.slide_in_left, android.R.anim.slide_out_right);
            
            CustomTabsIntent customTabsIntent = builder.build();
            
            // Launch the Custom Tab
            customTabsIntent.launchUrl(currentActivity, Uri.parse(authUrl));
            
        } catch (Exception e) {
            Log.e(TAG, "Failed to launch Custom Tabs, falling back to browser", e);
            // Fallback to default browser
            Intent browserIntent = new Intent(Intent.ACTION_VIEW, Uri.parse(authUrl));
            currentActivity.startActivity(browserIntent);
        }
    }
    
    /**
     * Generate secure random state for CSRF protection
     */
    private String generateSecureState() {
        SecureRandom random = new SecureRandom();
        byte[] bytes = new byte[32];
        random.nextBytes(bytes);
        return Base64.getUrlEncoder().withoutPadding().encodeToString(bytes);
    }
    
    /**
     * Validate the state parameter from OAuth callback
     */
    public boolean validateState(String receivedState) {
        if (state == null || receivedState == null) {
            return false;
        }
        return state.equals(receivedState);
    }
    
    /**
     * Send error message to Unity
     */
    private void sendErrorToUnity(String errorMessage) {
        try {
            UnityPlayer.UnitySendMessage("OAuthManager", "OnOAuthError", errorMessage);
        } catch (Exception e) {
            Log.e(TAG, "Failed to send error to Unity", e);
        }
    }
    
    /**
     * Get OAuth configuration info for debugging
     */
    public String getOAuthInfo() {
        return String.format("{\"clientId\":\"%s\",\"redirectUri\":\"%s\",\"configured\":%b}", 
                             clientId != null ? clientId.substring(0, Math.min(clientId.length(), 20)) + "..." : "null",
                             REDIRECT_URI,
                             clientId != null);
    }
    
    /**
     * Check if Custom Tabs are available on the device
     */
    public boolean isCustomTabsAvailable() {
        try {
            Context context = currentActivity;
            if (context == null) return false;
            
            Intent customTabsIntent = new Intent("android.support.customtabs.action.CustomTabsService");
            customTabsIntent.setPackage("com.android.chrome");
            
            return context.getPackageManager().resolveService(customTabsIntent, 0) != null;
        } catch (Exception e) {
            Log.w(TAG, "Error checking Custom Tabs availability", e);
            return false;
        }
    }
    
    /**
     * Clean up resources
     */
    public void cleanup() {
        state = null;
        Log.d(TAG, "GoogleOAuthManager cleaned up");
    }
}