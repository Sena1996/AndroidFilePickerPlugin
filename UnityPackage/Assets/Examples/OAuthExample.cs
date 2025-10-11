using UnityEngine;
using UnityEngine.UI;
using UnityServiceBridge.Core;
using UnityServiceBridge.Services.OAuth;

/// <summary>
/// Example script demonstrating Google OAuth integration
/// Shows how to use the OAuth service for Google authentication
/// </summary>
public class OAuthExample : MonoBehaviour
{
    [Header("OAuth Configuration")]
    [Tooltip("Your Google OAuth Client ID from Google Cloud Console")]
    public string googleClientId = "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com";
    
    [Header("UI References")]
    public Button signInButton;
    public Button signOutButton;
    public Text statusText;
    public Text resultText;
    
    [Header("OAuth Scopes")]
    public string[] requestedScopes = { "openid", "profile", "email" };
    
    // OAuth state
    private bool isAuthenticated = false;
    private string currentAuthCode;
    
    void Start()
    {
        // Initialize UI
        InitializeUI();
        
        // Configure OAuth service
        ConfigureOAuthService();
        
        // Subscribe to OAuth events
        SubscribeToOAuthEvents();
        
        UpdateUI();
    }
    
    void InitializeUI()
    {
        if (signInButton != null)
        {
            signInButton.onClick.AddListener(OnSignInClick);
        }
        
        if (signOutButton != null)
        {
            signOutButton.onClick.AddListener(OnSignOutClick);
        }
        
        UpdateStatusText("OAuth Example Ready");
    }
    
    void ConfigureOAuthService()
    {
        try
        {
            // Ensure ServiceBridge is initialized
            if (ServiceBridge.Instance.OAuthService != null)
            {
                // Configure OAuth with your client ID and scopes
                ServiceBridge.Services.OAuth.SetGoogleClientId(googleClientId);
                ServiceBridge.Services.OAuth.SetOAuthScopes(requestedScopes);
                
                UpdateStatusText("OAuth Service Configured");
                Debug.Log("[OAuthExample] OAuth service configured successfully");
            }
            else
            {
                UpdateStatusText("OAuth Service Not Available");
                Debug.LogError("[OAuthExample] OAuth service not available");
            }
        }
        catch (System.Exception e)
        {
            UpdateStatusText($"Configuration Error: {e.Message}");
            Debug.LogError($"[OAuthExample] Failed to configure OAuth: {e.Message}");
        }
    }
    
    void SubscribeToOAuthEvents()
    {
        // Subscribe to OAuth service events
        if (ServiceBridge.Services.OAuth != null)
        {
            ServiceBridge.Services.OAuth.OnAuthenticationResult += OnOAuthResult;
        }
        
        // Subscribe to OAuth manager events (direct)
        OAuthManager.OnAuthSuccess += OnDirectAuthSuccess;
        OAuthManager.OnAuthError += OnDirectAuthError;
    }
    
    void OnSignInClick()
    {
        if (ServiceBridge.Services.OAuth == null)
        {
            UpdateStatusText("OAuth service not available");
            return;
        }
        
        if (string.IsNullOrEmpty(googleClientId) || googleClientId == "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com")
        {
            UpdateStatusText("Please configure your Google Client ID");
            UpdateResultText("Error: Google Client ID not configured. Please set your client ID in the inspector.");
            return;
        }
        
        UpdateStatusText("Starting Google OAuth...");
        UpdateResultText("Opening Google authentication...");
        
        // Start OAuth flow
        ServiceBridge.Services.OAuth.SignInWithGoogle(OnOAuthComplete);
    }
    
    void OnSignOutClick()
    {
        // Clear authentication state
        isAuthenticated = false;
        currentAuthCode = null;
        
        UpdateStatusText("Signed out");
        UpdateResultText("User signed out successfully");
        UpdateUI();
    }
    
    void OnOAuthComplete(OAuthResult result)
    {
        if (result.Success)
        {
            isAuthenticated = true;
            currentAuthCode = result.AuthCode;
            
            UpdateStatusText("Authentication Successful");
            UpdateResultText($"Success! Auth Code received: {result.AuthCode.Substring(0, 20)}...");
            
            Debug.Log($"[OAuthExample] OAuth successful. Auth code: {result.AuthCode}");
            
            // Here you would typically exchange the auth code for tokens
            // using your backend service or AWS Cognito
            ExchangeAuthCodeForTokens(result.AuthCode);
        }
        else
        {
            isAuthenticated = false;
            UpdateStatusText("Authentication Failed");
            UpdateResultText($"Error: {result.ErrorMessage}");
            
            Debug.LogError($"[OAuthExample] OAuth failed: {result.ErrorCode} - {result.ErrorMessage}");
        }
        
        UpdateUI();
    }
    
    void OnOAuthResult(OAuthResult result)
    {
        // This is called via the OAuth service event
        Debug.Log($"[OAuthExample] OAuth result via service: Success={result.Success}");
    }
    
    void OnDirectAuthSuccess(string authCode)
    {
        Debug.Log($"[OAuthExample] Direct OAuth success: {authCode}");
    }
    
    void OnDirectAuthError(string error)
    {
        Debug.LogError($"[OAuthExample] Direct OAuth error: {error}");
    }
    
    void ExchangeAuthCodeForTokens(string authCode)
    {
        // TODO: Implement token exchange with your backend or AWS Cognito
        // This is where you would typically:
        // 1. Send the auth code to your backend server
        // 2. Backend exchanges code for access/refresh tokens with Google
        // 3. Backend exchanges Google token for your app's JWT/session token
        // 4. Return the final token to the Unity app
        
        UpdateResultText($"Auth code ready for token exchange: {authCode.Substring(0, 20)}...\n\nNext: Implement token exchange with your backend service.");
        Debug.Log($"[OAuthExample] Ready to exchange auth code for tokens: {authCode}");
    }
    
    void UpdateUI()
    {
        if (signInButton != null)
        {
            signInButton.interactable = !isAuthenticated;
        }
        
        if (signOutButton != null)
        {
            signOutButton.interactable = isAuthenticated;
        }
    }
    
    void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            statusText.text = $"Status: {message}";
        }
        
        Debug.Log($"[OAuthExample] {message}");
    }
    
    void UpdateResultText(string message)
    {
        if (resultText != null)
        {
            resultText.text = message;
        }
    }
    
    // Test OAuth configuration
    [ContextMenu("Test OAuth Configuration")]
    void TestOAuthConfiguration()
    {
        if (ServiceBridge.Services.OAuth != null)
        {
            bool customTabsAvailable = ServiceBridge.Services.OAuth.IsCustomTabsAvailable();
            string oauthInfo = ServiceBridge.Services.OAuth.GetOAuthInfo();
            
            Debug.Log($"[OAuthExample] Custom Tabs Available: {customTabsAvailable}");
            Debug.Log($"[OAuthExample] OAuth Info: {oauthInfo}");
            
            UpdateResultText($"Custom Tabs Available: {customTabsAvailable}\nOAuth Info: {oauthInfo}");
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        if (ServiceBridge.Services.OAuth != null)
        {
            ServiceBridge.Services.OAuth.OnAuthenticationResult -= OnOAuthResult;
        }
        
        OAuthManager.OnAuthSuccess -= OnDirectAuthSuccess;
        OAuthManager.OnAuthError -= OnDirectAuthError;
        
        // Clean up UI event listeners
        if (signInButton != null)
        {
            signInButton.onClick.RemoveListener(OnSignInClick);
        }
        
        if (signOutButton != null)
        {
            signOutButton.onClick.RemoveListener(OnSignOutClick);
        }
    }
}