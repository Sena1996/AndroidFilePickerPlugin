package com.elipsetech.elipse.oauth;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.util.Log;
import com.unity3d.player.UnityPlayer;

/**
 * OAuth Callback Activity for handling deep links from Google OAuth flow
 * This activity is launched when Google redirects back to our app with auth code
 */
public class OAuthCallbackActivity extends Activity {
    private static final String TAG = "OAuthCallback";
    
    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        
        try {
            // Get the OAuth callback URL from intent
            Intent intent = getIntent();
            Uri data = intent.getData();
            
            if (data != null) {
                String callbackUrl = data.toString();
                Log.d(TAG, "Received OAuth callback URL");
                
                // Extract auth code or error from URL
                String authCode = data.getQueryParameter("code");
                String error = data.getQueryParameter("error");
                
                if (authCode != null) {
                    // Success - send auth code to Unity
                    Log.d(TAG, "OAuth success - sending code to Unity");
                    UnityPlayer.UnitySendMessage(
                        "OAuthManager",      // GameObject name in Unity
                        "OnOAuthSuccess",    // Method name
                        authCode             // The authorization code
                    );
                } else if (error != null) {
                    // Error occurred during OAuth
                    Log.e(TAG, "OAuth error: " + error);
                    String errorDescription = data.getQueryParameter("error_description");
                    String errorMessage = error + (errorDescription != null ? ": " + errorDescription : "");
                    
                    UnityPlayer.UnitySendMessage(
                        "OAuthManager",      // GameObject name in Unity
                        "OnOAuthError",      // Method name
                        errorMessage         // Error details
                    );
                } else {
                    // No code or error - invalid callback
                    Log.e(TAG, "Invalid OAuth callback - no code or error");
                    UnityPlayer.UnitySendMessage(
                        "OAuthManager",
                        "OnOAuthError",
                        "Invalid OAuth callback received"
                    );
                }
            } else {
                // No data in intent
                Log.e(TAG, "OAuth callback with no data");
                UnityPlayer.UnitySendMessage(
                    "OAuthManager",
                    "OnOAuthError",
                    "No data received in OAuth callback"
                );
            }
        } catch (Exception e) {
            Log.e(TAG, "Error processing OAuth callback", e);
            UnityPlayer.UnitySendMessage(
                "OAuthManager",
                "OnOAuthError",
                "Error processing OAuth callback: " + e.getMessage()
            );
        }
        
        // Close this activity and return to Unity
        finish();
    }
    
    @Override
    protected void onNewIntent(Intent intent) {
        super.onNewIntent(intent);
        // Handle the case where the activity is already running
        setIntent(intent);
        onCreate(null);
    }
}