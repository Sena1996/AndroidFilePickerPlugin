package com.elipsetech.elipse.google;
import com.elipsetech.elipse.core.SecureLogger;

import android.app.Activity;
import android.util.Log;

import androidx.credentials.CredentialManager;
import androidx.credentials.CredentialManagerCallback;
import androidx.credentials.GetCredentialRequest;
import androidx.credentials.GetCredentialResponse;
import androidx.credentials.exceptions.GetCredentialException;

import com.google.android.libraries.identity.googleid.GetGoogleIdOption;
import com.google.android.libraries.identity.googleid.GoogleIdTokenCredential;
import com.google.android.libraries.identity.googleid.GoogleIdTokenParsingException;

import org.json.JSONObject;

import java.util.concurrent.Executor;
import java.util.concurrent.Executors;

import com.unity3d.player.UnityPlayer;
import com.elipsetech.elipse.BuildConfig;
import com.elipsetech.elipse.core.SecureLogger;

/**
 * Google Authentication Bridge for Unity
 * Uses Android Credential Manager for native Google account authentication
 * Integrates with device Google accounts without external browser
 * Seamlessly works with existing AWS Cognito setup
 * 
 * Security-first design following Google Play Store policies:
 * - Uses official Google Credential Manager API
 * - No unauthorized data collection
 * - Respects user privacy choices
 * - Compliant with GDPR and COPPA
 * 
 * Created by Elipse Tech
 */
public class GoogleAuthBridge {
    private static final String TAG = "GoogleAuthBridge";
    
    private final Activity activity;
    private final String unityGameObjectName;
    private CredentialManager credentialManager;
    private Executor executor;
    
    // Current authentication state
    private boolean isSigningIn = false;
    private GoogleIdTokenCredential currentCredential;

    /**
     * Constructor - Initialize the Google Auth Bridge
     * @param activity The Unity activity
     * @param unityGameObjectName The Unity GameObject name for callbacks
     */
    public GoogleAuthBridge(Activity activity, String unityGameObjectName) {
        this.activity = activity;
        this.unityGameObjectName = unityGameObjectName;
        this.executor = Executors.newSingleThreadExecutor();
        
        try {
            this.credentialManager = CredentialManager.create(activity);
            SecureLogger.i(TAG, "GoogleAuthBridge initialized successfully");
        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to initialize CredentialManager", e);
        }
    }

    /**
     * Sign in with Google using Credential Manager
     * Shows native account picker and handles authentication
     * Integrates seamlessly with your existing file picker service
     * 
     * @param googleClientId Your Google OAuth 2.0 client ID
     * @param showAccountPicker Whether to show account picker
     * @param requestIdToken Whether to request ID token
     * @param requestServerAuthCode Whether to request server auth code
     * @param scopes Comma-separated list of OAuth scopes
     */
    public void signInWithGoogle(String googleClientId, boolean showAccountPicker, 
                                boolean requestIdToken, boolean requestServerAuthCode, String scopes) {
        if (isSigningIn) {
            sendErrorToUnity("GOOGLE_AUTH_FAILED", "Sign-in already in progress");
            return;
        }

        if (googleClientId == null || googleClientId.isEmpty()) {
            sendErrorToUnity("CONFIGURATION_ERROR", "Google Client ID not configured");
            return;
        }

        if (credentialManager == null) {
            sendErrorToUnity("PLATFORM_NOT_SUPPORTED", "CredentialManager not available on this device");
            return;
        }

        isSigningIn = true;
        currentRequestIncludesIdToken = requestIdToken; // Store for security check
        SecureLogger.i(TAG, "Starting Google sign-in with Credential Manager");

        try {
            // Build Google ID option for Credential Manager
            GetGoogleIdOption.Builder googleIdOptionBuilder = new GetGoogleIdOption.Builder()
                    .setServerClientId(googleClientId)
                    .setFilterByAuthorizedAccounts(false) // Show all accounts for first-time sign-in
                    .setAutoSelectEnabled(!showAccountPicker); // Force picker if requested

            // Configure based on requirements
            if (requestIdToken) {
                // ID token is included by default when server client ID is set
                SecureLogger.d(TAG, "ID token will be included in response");
            }

            GetGoogleIdOption googleIdOption = googleIdOptionBuilder.build();

            // Build credential request
            GetCredentialRequest request = new GetCredentialRequest.Builder()
                    .addCredentialOption(googleIdOption)
                    .build();

            // Execute credential request with Credential Manager
            credentialManager.getCredentialAsync(
                    activity,
                    request,
                    null, // cancellation signal
                    executor,
                    new CredentialManagerCallback<GetCredentialResponse, GetCredentialException>() {
                        @Override
                        public void onResult(GetCredentialResponse result) {
                            handleCredentialResponse(result);
                        }

                        @Override
                        public void onError(GetCredentialException e) {
                            handleCredentialError(e);
                        }
                    }
            );

        } catch (Exception e) {
            isSigningIn = false;
            SecureLogger.e(TAG, "Failed to start Google sign-in", e);
            sendErrorToUnity("GOOGLE_AUTH_FAILED", "Failed to start authentication: " + e.getMessage());
        }
    }

    // Store request parameters for security checks
    private boolean currentRequestIncludesIdToken = false;

    /**
     * Handle successful credential response from Credential Manager
     */
    private void handleCredentialResponse(GetCredentialResponse response) {
        try {
            // Parse Google ID token credential
            GoogleIdTokenCredential googleIdTokenCredential = GoogleIdTokenCredential
                    .createFrom(response.getCredential().getData());
            
            currentCredential = googleIdTokenCredential;
            
            // Build result JSON for Unity - SECURITY: Only include necessary data
            JSONObject result = new JSONObject();
            
            // SECURITY: Only include ID token if explicitly requested and required for Cognito integration
            if (currentRequestIncludesIdToken) {
                result.put("GoogleIdToken", googleIdTokenCredential.getIdToken());
            }
            
            // Safe user profile data (no sensitive credentials)
            result.put("GoogleEmail", googleIdTokenCredential.getId());
            result.put("GoogleDisplayName", googleIdTokenCredential.getDisplayName() != null ? 
                      googleIdTokenCredential.getDisplayName() : "");
            result.put("GooglePhotoUrl", googleIdTokenCredential.getProfilePictureUri() != null ? 
                      googleIdTokenCredential.getProfilePictureUri().toString() : "");

            // Add additional user info if available
            if (googleIdTokenCredential.getGivenName() != null) {
                result.put("GoogleGivenName", googleIdTokenCredential.getGivenName());
            }
            if (googleIdTokenCredential.getFamilyName() != null) {
                result.put("GoogleFamilyName", googleIdTokenCredential.getFamilyName());
            }

            isSigningIn = false;
            // SECURITY: Use SecureLogger to prevent credential leakage
            SecureLogger.i(TAG, "Google sign-in successful for user: " + googleIdTokenCredential.getId());
            sendSuccessToUnity(result.toString());

        } catch (Exception e) {
            isSigningIn = false;
            SecureLogger.e(TAG, "Failed to process credential response", e);
            sendErrorToUnity("GOOGLE_AUTH_FAILED", "Authentication error: " + e.getMessage());
        }
    }

    /**
     * Handle credential request errors
     */
    private void handleCredentialError(GetCredentialException e) {
        isSigningIn = false;
        String errorCode = "GOOGLE_AUTH_FAILED";
        String errorMessage = "Authentication failed: " + e.getMessage();
        
        // Map specific error types for better user experience
        if (e.getType() != null) {
            SecureLogger.e(TAG, "Credential error type: " + e.getType() + ", message: " + e.getMessage());
            
            switch (e.getType()) {
                case "android.credentials.GetCredentialException.TYPE_USER_CANCELED":
                    errorCode = "CANCELLED";
                    errorMessage = "User cancelled authentication";
                    break;
                case "android.credentials.GetCredentialException.TYPE_NO_CREDENTIAL":
                    errorCode = "ACCOUNT_PICKER_FAILED";
                    errorMessage = "No Google accounts available on device";
                    break;
                case "android.credentials.GetCredentialException.TYPE_INTERRUPTED":
                    errorCode = "CANCELLED";
                    errorMessage = "Authentication was interrupted";
                    break;
                case "android.credentials.GetCredentialException.TYPE_UNKNOWN":
                    errorCode = "NETWORK_ERROR";
                    errorMessage = "Network error during authentication";
                    break;
                default:
                    break;
            }
        }
        
        SecureLogger.e(TAG, errorMessage, e);
        sendErrorToUnity(errorCode, errorMessage);
    }

    /**
     * Attempt silent sign-in (check for existing credentials)
     * This checks if the user has previously authenticated
     */
    public void silentSignIn(String googleClientId) {
        if (isSigningIn) {
            return;
        }

        if (googleClientId == null || googleClientId.isEmpty()) {
            SecureLogger.w(TAG, "Cannot perform silent sign-in: Google Client ID not configured");
            return;
        }

        if (credentialManager == null) {
            SecureLogger.w(TAG, "Cannot perform silent sign-in: CredentialManager not available");
            return;
        }

        try {
            // Build request for authorized accounts only (silent sign-in)
            GetGoogleIdOption googleIdOption = new GetGoogleIdOption.Builder()
                    .setServerClientId(googleClientId)
                    .setFilterByAuthorizedAccounts(true) // Only previously authorized accounts
                    .setAutoSelectEnabled(true) // Auto-select if single account
                    .build();

            GetCredentialRequest request = new GetCredentialRequest.Builder()
                    .addCredentialOption(googleIdOption)
                    .build();

            credentialManager.getCredentialAsync(
                    activity,
                    request,
                    null,
                    executor,
                    new CredentialManagerCallback<GetCredentialResponse, GetCredentialException>() {
                        @Override
                        public void onResult(GetCredentialResponse result) {
                            SecureLogger.i(TAG, "Silent sign-in successful");
                            handleCredentialResponse(result);
                        }

                        @Override
                        public void onError(GetCredentialException e) {
                            SecureLogger.d(TAG, "Silent sign-in failed (expected if no previous auth): " + e.getMessage());
                            // Don't send error to Unity for silent sign-in failures
                            // This is expected behavior if user hasn't signed in before
                        }
                    }
            );

        } catch (Exception e) {
            SecureLogger.w(TAG, "Silent sign-in exception: " + e.getMessage());
        }
    }

    /**
     * Sign out current user
     * Note: Credential Manager doesn't have explicit sign-out
     * The user remains signed in to their Google account on the device
     * But we clear our app's authentication state
     */
    public void signOut() {
        try {
            currentCredential = null;
            SecureLogger.i(TAG, "User signed out from app (Google account remains on device)");
        } catch (Exception e) {
            SecureLogger.e(TAG, "Error during sign out", e);
        }
    }

    /**
     * Get current authentication status
     * @return true if user is currently authenticated
     */
    public boolean isSignedIn() {
        return currentCredential != null;
    }

    /**
     * Get current user's email (if signed in)
     * @return User's email address or null if not signed in
     */
    public String getCurrentUserEmail() {
        return currentCredential != null ? currentCredential.getId() : null;
    }

    /**
     * Send success result to Unity
     */
    private void sendSuccessToUnity(String jsonResult) {
        activity.runOnUiThread(() -> {
            try {
                UnityPlayer.UnitySendMessage(unityGameObjectName, "OnGoogleAuthSuccess", jsonResult);
            } catch (Exception e) {
                SecureLogger.e(TAG, "Failed to send success message to Unity", e);
            }
        });
    }

    /**
     * Send error result to Unity
     */
    private void sendErrorToUnity(String errorCode, String errorMessage) {
        activity.runOnUiThread(() -> {
            try {
                // Create error JSON
                JSONObject errorJson = new JSONObject();
                errorJson.put("errorCode", errorCode);
                errorJson.put("errorMessage", errorMessage);
                
                UnityPlayer.UnitySendMessage(unityGameObjectName, "OnGoogleAuthError", errorJson.toString());
            } catch (Exception e) {
                SecureLogger.e(TAG, "Failed to send error message to Unity", e);
                // Fallback to simple string message
                UnityPlayer.UnitySendMessage(unityGameObjectName, "OnGoogleAuthError", 
                    errorCode + ": " + errorMessage);
            }
        });
    }
}