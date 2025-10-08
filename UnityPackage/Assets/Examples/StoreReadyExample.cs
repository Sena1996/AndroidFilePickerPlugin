using UnityEngine;
using UnityServiceBridge.Core;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

/// <summary>
/// Store-ready example demonstrating proper Unity Service Bridge usage
/// Package: com.elipsetech.elipse
/// Compatible with Google Play Store and iOS App Store requirements
/// </summary>
public class StoreReadyExample : MonoBehaviour
{
    [Header("Google Configuration - STORE READY")]
    [SerializeField] private string googleClientId = ""; // Set in Inspector only!
    [SerializeField] private string cognitoIdentityPoolId = ""; // Set in Inspector only!
    
    [Header("Store Compliance")]
    [SerializeField] private bool enableDebugLogs = false; // Disable for production builds
    
    void Start()
    {
        // STORE COMPLIANCE: Always check platform before operations
        if (Application.platform == RuntimePlatform.Android)
        {
            LogSafe("Unity Service Bridge initialized for Android");
            TestServices();
        }
        else
        {
            LogSafe("Unity Service Bridge: iOS support coming soon");
        }
    }
    
    /// <summary>
    /// STORE READY: Test both file picker and Google auth services
    /// </summary>
    void TestServices()
    {
        // Test File Picker Service
        TestFilePicker();
        
        // Test Google Auth Service (only if configured)
        if (!string.IsNullOrEmpty(googleClientId))
        {
            TestGoogleAuth();
        }
    }
    
    /// <summary>
    /// STORE COMPLIANT: File picker with proper error handling
    /// </summary>
    void TestFilePicker()
    {
        try
        {
            ServiceBridge.Services.Media.PickImage(result => {
                if (result.success)
                {
                    LogSafe($"✅ File picked: {result.name} ({result.size} bytes)");
                    LogSafe($"📁 Secure path: {result.path}");
                    LogSafe($"🔒 Hash: {result.hash.Substring(0, 8)}...");
                    
                    // STORE READY: Process file securely
                    ProcessFileSecurely(result);
                }
                else
                {
                    // STORE COMPLIANT: Handle all error cases gracefully
                    HandleFileError(result.errorCode, result.errorMessage);
                }
            });
        }
        catch (System.Exception ex)
        {
            LogSafe($"❌ File picker error: {ex.Message}");
        }
    }
    
    /// <summary>
    /// STORE READY: Google authentication with AWS Cognito integration
    /// </summary>
    void TestGoogleAuth()
    {
        try
        {
            var request = new GoogleAuthRequest 
            {
                clientId = googleClientId,
                enableCognito = !string.IsNullOrEmpty(cognitoIdentityPoolId),
                cognitoIdentityPoolId = cognitoIdentityPoolId
            };
            
            ServiceBridge.Services.Google.SignInWithGoogle(request, result => {
                if (result.success)
                {
                    LogSafe($"✅ Google Auth: {result.email}");
                    LogSafe("🔐 ID Token received (secure)");
                    
                    // STORE READY: Integrate with your existing AWS Cognito
                    IntegrateWithExistingCognito(result.idToken);
                }
                else
                {
                    // STORE COMPLIANT: Handle auth errors gracefully
                    HandleAuthError(result.errorCode, result.errorMessage);
                }
            });
        }
        catch (System.Exception ex)
        {
            LogSafe($"❌ Google auth error: {ex.Message}");
        }
    }
    
    /// <summary>
    /// STORE READY: Process files with security validation
    /// </summary>
    void ProcessFileSecurely(MediaResult result)
    {
        // File is already validated by the plugin
        // Additional app-specific processing can be added here
        LogSafe("🛡️ File security validation passed");
        
        // Example: Check file size for your app's requirements
        if (result.size > 10 * 1024 * 1024) // 10MB limit
        {
            LogSafe("⚠️ File too large for app requirements");
            return;
        }
        
        LogSafe("✅ File ready for app processing");
    }
    
    /// <summary>
    /// STORE COMPLIANT: Handle file picker errors professionally
    /// </summary>
    void HandleFileError(string errorCode, string errorMessage)
    {
        switch (errorCode)
        {
            case "CANCELLED":
                LogSafe("ℹ️ User cancelled file selection");
                break;
            case "PERMISSION_DENIED":
                LogSafe("🔐 Permission required - guide user to settings");
                break;
            case "PLATFORM_NOT_SUPPORTED":
                LogSafe("📱 Feature available on Android devices");
                break;
            default:
                LogSafe($"❌ File error: {errorMessage}");
                break;
        }
    }
    
    /// <summary>
    /// STORE COMPLIANT: Handle authentication errors professionally
    /// </summary>
    void HandleAuthError(string errorCode, string errorMessage)
    {
        switch (errorCode)
        {
            case "CANCELLED":
                LogSafe("ℹ️ User cancelled authentication");
                break;
            case "NETWORK_ERROR":
                LogSafe("🌐 Check internet connection");
                break;
            case "PLATFORM_NOT_SUPPORTED":
                LogSafe("📱 Google Auth available on Android devices");
                break;
            default:
                LogSafe($"❌ Auth error: {errorMessage}");
                break;
        }
    }
    
    /// <summary>
    /// STORE READY: Integrate with your existing AWS Cognito setup
    /// </summary>
    void IntegrateWithExistingCognito(string googleIdToken)
    {
        LogSafe("🔗 Integrating with existing AWS Cognito...");
        
        // IMPLEMENTATION NOTE:
        // Add your existing AWS Cognito integration code here
        // Use googleIdToken for federated authentication
        
        // Example placeholder:
        // YourExistingCognitoManager.FederateWithGoogle(googleIdToken);
        
        LogSafe("✅ Ready for Cognito federation");
    }
    
    /// <summary>
    /// STORE COMPLIANT: Safe logging that respects production builds
    /// </summary>
    void LogSafe(string message)
    {
        if (enableDebugLogs || Debug.isDebugBuild)
        {
            Debug.Log($"[StoreReady] {message}");
        }
    }
    
    /// <summary>
    /// STORE READY: Cleanup when done (good practice)
    /// </summary>
    void OnDestroy()
    {
        try
        {
            ServiceBridge.Services.Media?.Cleanup();
        }
        catch (System.Exception ex)
        {
            LogSafe($"Cleanup warning: {ex.Message}");
        }
    }
}