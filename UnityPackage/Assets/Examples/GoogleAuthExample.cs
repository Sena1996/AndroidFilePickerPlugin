using UnityEngine;
using UnityServiceBridge.Core;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

/// <summary>
/// Example demonstrating seamless integration between Google Authentication and File Picker
/// Shows how to use both services together with your existing AWS Cognito setup
/// </summary>
public class GoogleAuthExample : MonoBehaviour
{
    [Header("Google Configuration")]
    [SerializeField] private string googleClientId = ""; // SECURITY: Set this in inspector, not in code
    
    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Button signInButton;
    [SerializeField] private UnityEngine.UI.Button signOutButton;
    [SerializeField] private UnityEngine.UI.Button pickFileButton;
    [SerializeField] private UnityEngine.UI.Text statusText;
    [SerializeField] private UnityEngine.UI.Text userInfoText;

    private void Start()
    {
        // Initialize the service bridge
        InitializeServices();
        
        // Setup UI
        SetupUI();
        
        // Subscribe to auth state changes
        if (ServiceBridge.Services.Google != null)
        {
            ServiceBridge.Services.Google.AuthStateChanged += OnAuthStateChanged;
            ServiceBridge.Services.Google.AuthenticationCompleted += OnAuthenticationCompleted;
        }
    }

    private void InitializeServices()
    {
        // Enable Google service in ServiceBridge
        var bridge = ServiceBridge.Instance;
        bridge.enableGoogleService = true;
        
        // Ensure configuration exists
        if (bridge.configuration == null)
        {
            Debug.LogWarning("ServiceBridge configuration is null, creating default configuration");
            bridge.InitializeBridge(); // This will create default configuration
        }
        
        // Configure Google service
        if (bridge.configuration?.googleServiceConfig != null)
        {
            bridge.configuration.googleServiceConfig.googleClientId = googleClientId;
            bridge.configuration.googleServiceConfig.enableGoogleAuth = true;
            bridge.configuration.googleServiceConfig.enableCognitoIntegration = true; // Enable for AWS Cognito
            bridge.configuration.googleServiceConfig.showAccountPicker = true;
        }
        
        Debug.Log("GoogleAuthExample: Services initialized");
        
        // Check device capabilities
        CheckDeviceCapabilities();
    }

    private void SetupUI()
    {
        if (signInButton != null)
            signInButton.onClick.AddListener(SignInWithGoogle);
            
        if (signOutButton != null)
            signOutButton.onClick.AddListener(SignOut);
            
        if (pickFileButton != null)
            pickFileButton.onClick.AddListener(PickFileAsAuthenticatedUser);
            
        UpdateUIState();
    }

    #region Google Authentication Methods
    
    /// <summary>
    /// Sign in with Google using native account picker
    /// Integrates with your existing AWS Cognito setup
    /// </summary>
    public void SignInWithGoogle()
    {
        if (ServiceBridge.Services.Google == null)
        {
            UpdateStatus("Google service not available");
            return;
        }

        // SECURITY: Validate Google Client ID before proceeding
        if (string.IsNullOrEmpty(googleClientId) || !googleClientId.Contains(".apps.googleusercontent.com"))
        {
            UpdateStatus("Error: Invalid Google Client ID configuration");
            Debug.LogError("GoogleAuthExample: Google Client ID must be properly configured");
            return;
        }

        UpdateStatus("Signing in with Google...");
        
        // Create authentication request
        var request = new GoogleAuthRequest
        {
            ShowAccountPicker = true,
            RequestIdToken = true,
            RequestServerAuthCode = false, // Set to true if you need server-side auth
            Scopes = new[] { "email", "profile" },
            GoogleClientId = googleClientId
        };

        // Sign in with Google
        ServiceBridge.Services.Google.SignInWithGoogle(request, OnGoogleAuthResult);
    }

    /// <summary>
    /// Sign out from Google and clear session
    /// </summary>
    public void SignOut()
    {
        if (ServiceBridge.Services.Google == null)
        {
            UpdateStatus("Google service not available");
            return;
        }

        ServiceBridge.Services.Google.SignOut();
        UpdateStatus("Signed out");
        UpdateUserInfo("");
        UpdateUIState();
    }

    /// <summary>
    /// Check if user is currently signed in
    /// </summary>
    public bool IsSignedIn()
    {
        return ServiceBridge.Services.Google?.IsSignedIn() ?? false;
    }

    #endregion

    #region File Picker Integration

    /// <summary>
    /// Example: Pick a file as an authenticated user
    /// Shows seamless integration between Google Auth and File Picker
    /// </summary>
    public void PickFileAsAuthenticatedUser()
    {
        // Check if user is authenticated
        if (!IsSignedIn())
        {
            UpdateStatus("Please sign in first to access files");
            return;
        }

        // User is authenticated - proceed with file picking
        UpdateStatus("Opening file picker...");
        
        var request = new DocumentRequest
        {
            MimeTypes = new[] { "image/*", "application/pdf", "text/*" },
            Title = "Select File (Authenticated User)",
            MaxFileSize = 50 * 1024 * 1024 // 50MB
        };

        ServiceBridge.Services.Media.PickDocument(request, OnFilePickResult);
    }

    /// <summary>
    /// Example: Pick multiple files with user context
    /// </summary>
    public void PickMultipleFilesAsAuthenticatedUser()
    {
        if (!IsSignedIn())
        {
            UpdateStatus("Please sign in first to access files");
            return;
        }

        var request = new MultiDocumentRequest
        {
            MimeTypes = new[] { "image/*" },
            MaxFiles = 5,
            AllowMixedTypes = false,
            Title = "Select Images (Authenticated User)"
        };

        ServiceBridge.Services.Media.PickMultipleDocuments(request, OnMultipleFilePickResult);
    }

    #endregion

    #region Event Handlers

    private void OnAuthStateChanged(object sender, AuthState newState)
    {
        Debug.Log($"Auth state changed to: {newState}");
        UpdateUIState();
        
        switch (newState)
        {
            case AuthState.SigningIn:
                UpdateStatus("Signing in...");
                break;
            case AuthState.SignedIn:
                UpdateStatus("Signed in successfully");
                break;
            case AuthState.SignedOut:
                UpdateStatus("Signed out");
                break;
            case AuthState.Error:
                UpdateStatus("Authentication error");
                break;
        }
    }

    private void OnAuthenticationCompleted(object sender, AuthResult result)
    {
        if (result.Success)
        {
            UpdateStatus($"Welcome, {result.UserProfile.DisplayName}!");
            UpdateUserInfo($"Email: {result.UserProfile.Email}\nProvider: {result.UserProfile.Provider}");
            
            // TODO: Here you can integrate with your existing AWS Cognito
            // Example: Pass result.GoogleIdToken to your Cognito authentication
            // SECURITY: Never log actual tokens, only their presence
            if (!string.IsNullOrEmpty(result.GoogleIdToken))
            {
                Debug.Log("Google ID Token available for Cognito integration");
                IntegrateWithCognito(result.GoogleIdToken);
            }
        }
        else
        {
            UpdateStatus($"Sign-in failed: {result.ErrorMessage}");
            UpdateUserInfo("");
        }
        
        UpdateUIState();
    }

    private void OnGoogleAuthResult(AuthResult result)
    {
        // This callback is also called, in addition to AuthenticationCompleted event
        Debug.Log($"Google Auth Result: Success={result.Success}, User={result.UserProfile?.Email}");
    }

    private void OnFilePickResult(MediaResult result)
    {
        if (result.Success)
        {
            var currentUser = ServiceBridge.Services.Google.CurrentUser;
            UpdateStatus($"File selected by {currentUser?.Email}: {result.Name}");
            Debug.Log($"File picked by authenticated user {currentUser?.Email}: {result.Path}");
            
            // TODO: You can now associate this file with the authenticated user
            // Example: Upload to user's folder in your backend, tagged with user ID
        }
        else
        {
            UpdateStatus($"File pick failed: {result.ErrorMessage}");
        }
    }

    private void OnMultipleFilePickResult(MediaResult[] results)
    {
        var successCount = 0;
        foreach (var result in results)
        {
            if (result.Success) successCount++;
        }
        
        var currentUser = ServiceBridge.Services.Google.CurrentUser;
        UpdateStatus($"{successCount} files selected by {currentUser?.Email}");
    }

    #endregion

    #region UI Updates

    private void UpdateUIState()
    {
        bool isSignedIn = IsSignedIn();
        
        if (signInButton != null)
            signInButton.interactable = !isSignedIn;
            
        if (signOutButton != null)
            signOutButton.interactable = isSignedIn;
            
        if (pickFileButton != null)
            pickFileButton.interactable = isSignedIn;
    }

    private void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
            
        Debug.Log($"GoogleAuthExample: {message}");
    }

    private void UpdateUserInfo(string info)
    {
        if (userInfoText != null)
            userInfoText.text = info;
    }

    #endregion

    #region Example: Integration with AWS Cognito
    
    /// <summary>
    /// Example method showing how to integrate Google authentication with AWS Cognito
    /// Replace this with your actual Cognito integration code
    /// </summary>
    private void IntegrateWithCognito(string googleIdToken)
    {
        // TODO: Replace this with your actual AWS Cognito integration
        // Example implementation:
        
        /*
        try 
        {
            // Use your existing Cognito setup
            // CognitoUser cognitoUser = userPool.GetUser("username");
            
            // Authenticate with Google ID token (example - implement based on your Cognito setup)
            // AuthFlowResponse response = await cognitoUser.AuthenticateWithGoogleTokenAsync(googleIdToken);
            
            if (response.AuthenticationResult != null)
            {
                Debug.Log("Successfully authenticated with Cognito using Google token");
                
                // Store Cognito tokens
                string cognitoAccessToken = response.AuthenticationResult.AccessToken;
                string cognitoIdToken = response.AuthenticationResult.IdToken;
                string cognitoRefreshToken = response.AuthenticationResult.RefreshToken;
                
                // Continue with your app logic
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"Cognito integration failed: {ex.Message}");
        }
        */
        
        Debug.Log("TODO: Integrate Google ID token with your existing AWS Cognito setup");
        Debug.Log($"Google ID Token available: {!string.IsNullOrEmpty(googleIdToken)}");
    }
    
    #endregion

    #region Device Capability Check

    /// <summary>
    /// Check what Google authentication methods are available on this device
    /// </summary>
    private void CheckDeviceCapabilities()
    {
        if (ServiceBridge.Services.Google != null)
        {
            try
            {
                string capabilities = ServiceBridge.Services.Google.GetAuthCapabilities();
                Debug.Log($"Device Google Auth Capabilities: {capabilities}");
                
                // Parse and display to user if needed
                var capJson = JsonUtility.FromJson<DeviceCapabilities>(capabilities);
                if (capJson != null)
                {
                    string methodInfo = $"Auth Methods Available: ";
                    if (capJson.credentialManager) methodInfo += "Credential Manager (2025) ";
                    if (capJson.playServices) methodInfo += "Play Services ";
                    
                    UpdateStatus($"Device ready - {methodInfo}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"Could not check device capabilities: {ex.Message}");
            }
        }
    }

    [System.Serializable]
    public class DeviceCapabilities
    {
        public bool credentialManager;
        public bool playServices;
        public string preferredMethod;
        public string packageName;
    }

    #endregion

    private void OnDestroy()
    {
        // Cleanup event subscriptions
        if (ServiceBridge.Services.Google != null)
        {
            ServiceBridge.Services.Google.AuthStateChanged -= OnAuthStateChanged;
            ServiceBridge.Services.Google.AuthenticationCompleted -= OnAuthenticationCompleted;
        }
    }
}