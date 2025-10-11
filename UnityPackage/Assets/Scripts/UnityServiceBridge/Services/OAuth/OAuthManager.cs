using System;
using UnityEngine;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.OAuth
{
    /// <summary>
    /// OAuth Manager for Google authentication using Custom Tabs
    /// Handles OAuth 2.0 flow following RFC 8252 and Google security requirements
    /// </summary>
    public class OAuthManager : MonoBehaviour
    {
        public static OAuthManager Instance { get; private set; }
        
        [Header("OAuth Configuration")]
        [Tooltip("Google OAuth Client ID from Google Cloud Console")]
        public string googleClientId;
        
        [Tooltip("OAuth scopes to request (e.g., openid, profile, email)")]
        public string[] oauthScopes = { "openid", "profile", "email" };
        
        // Events for OAuth results
        public static event Action<string> OnAuthSuccess;
        public static event Action<string> OnAuthError;
        
        // Internal state
        private bool isInitialized = false;
        private Action<string> currentSuccessCallback;
        private Action<string> currentErrorCallback;
        
#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject oauthManager;
#endif
        
        void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                
                // Set GameObject name for Android callbacks
                gameObject.name = "OAuthManager";
                
                InitializeOAuth();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Initialize OAuth with configuration
        /// </summary>
        private void InitializeOAuth()
        {
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                // Get the OAuth manager from Android plugin
                AndroidJavaClass oauthClass = new AndroidJavaClass("com.elipsetech.elipse.oauth.GoogleOAuthManager");
                oauthManager = oauthClass.CallStatic<AndroidJavaObject>("getInstance");
                
                if (!string.IsNullOrEmpty(googleClientId))
                {
                    // Initialize OAuth manager with scopes array
                    oauthManager.Call("initialize", googleClientId, oauthScopes);
                    isInitialized = true;
                    
                    Debug.Log("[OAuthManager] Initialized with Google OAuth");
                }
                else
                {
                    Debug.LogError("[OAuthManager] Google Client ID not configured");
                }
#else
                Debug.LogWarning("[OAuthManager] OAuth only works on Android device");
#endif
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthManager] Failed to initialize: {e.Message}");
            }
        }
        
        /// <summary>
        /// Start Google OAuth sign-in flow
        /// </summary>
        /// <param name="onSuccess">Callback for successful authentication (receives auth code)</param>
        /// <param name="onError">Callback for authentication errors</param>
        public void SignInWithGoogle(Action<string> onSuccess, Action<string> onError)
        {
            if (!isInitialized)
            {
                onError?.Invoke("OAuth not initialized");
                return;
            }
            
            // Store callbacks for when Android sends response
            currentSuccessCallback = onSuccess;
            currentErrorCallback = onError;
            
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                Debug.Log("[OAuthManager] Starting Google OAuth flow");
                oauthManager.Call("startGoogleAuth");
#else
                Debug.LogWarning("[OAuthManager] OAuth only works on Android device");
                onError?.Invoke("OAuth not supported in editor");
#endif
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthManager] Failed to start OAuth: {e.Message}");
                onError?.Invoke($"Failed to start OAuth: {e.Message}");
            }
        }
        
        /// <summary>
        /// Called by Android plugin when OAuth succeeds
        /// This method name must match what's used in UnitySendMessage
        /// </summary>
        public void OnOAuthSuccess(string authCode)
        {
            Debug.Log("[OAuthManager] OAuth success received from Android");
            
            try
            {
                // Trigger static event
                OnAuthSuccess?.Invoke(authCode);
                
                // Trigger callback
                currentSuccessCallback?.Invoke(authCode);
                
                // Clear callbacks
                ClearCallbacks();
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthManager] Error processing OAuth success: {e.Message}");
            }
        }
        
        /// <summary>
        /// Called by Android plugin when OAuth fails
        /// This method name must match what's used in UnitySendMessage
        /// </summary>
        public void OnOAuthError(string errorMessage)
        {
            Debug.LogError($"[OAuthManager] OAuth error: {errorMessage}");
            
            try
            {
                // Trigger static event
                OnAuthError?.Invoke(errorMessage);
                
                // Trigger callback
                currentErrorCallback?.Invoke(errorMessage);
                
                // Clear callbacks
                ClearCallbacks();
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthManager] Error processing OAuth error: {e.Message}");
            }
        }
        
        /// <summary>
        /// Clear stored callbacks
        /// </summary>
        private void ClearCallbacks()
        {
            currentSuccessCallback = null;
            currentErrorCallback = null;
        }
        
        /// <summary>
        /// Check if Custom Tabs are available on the device
        /// </summary>
        /// <returns>True if Custom Tabs are supported</returns>
        public bool IsCustomTabsAvailable()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (oauthManager != null)
            {
                return oauthManager.Call<bool>("isCustomTabsAvailable");
            }
#endif
            return false;
        }
        
        /// <summary>
        /// Get OAuth configuration information for debugging
        /// </summary>
        /// <returns>JSON string with OAuth config info</returns>
        public string GetOAuthInfo()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (oauthManager != null)
            {
                return oauthManager.Call<string>("getOAuthInfo");
            }
#endif
            return "{\"error\":\"Not available in editor\"}";
        }
        
        /// <summary>
        /// Set Google Client ID at runtime (useful for testing different configurations)
        /// </summary>
        /// <param name="clientId">Google OAuth Client ID</param>
        public void SetGoogleClientId(string clientId)
        {
            googleClientId = clientId;
            
            if (isInitialized)
            {
                // Re-initialize with new client ID
                InitializeOAuth();
            }
        }
        
        /// <summary>
        /// Set OAuth scopes at runtime
        /// </summary>
        /// <param name="scopes">Array of OAuth scopes</param>
        public void SetOAuthScopes(string[] scopes)
        {
            oauthScopes = scopes;
            
            if (isInitialized)
            {
                // Re-initialize with new scopes
                InitializeOAuth();
            }
        }
        
        /// <summary>
        /// Clean up OAuth resources
        /// </summary>
        void OnDestroy()
        {
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                oauthManager?.Call("cleanup");
#endif
                ClearCallbacks();
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthManager] Error during cleanup: {e.Message}");
            }
        }
        
        void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                // App resumed - might be returning from OAuth flow
                Debug.Log("[OAuthManager] App resumed");
            }
        }
    }
}