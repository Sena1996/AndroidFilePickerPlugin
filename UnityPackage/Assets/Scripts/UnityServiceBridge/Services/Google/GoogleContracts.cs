using System;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.Google
{
    #region Configuration
    /// <summary>
    /// Google service configuration
    /// </summary>
    [System.Serializable]
    public class GoogleConfiguration : ServiceConfiguration
    {
        [UnityEngine.Header("Google Authentication")]
        public bool enableGoogleAuth = true;
        public string googleClientId = "";
        public bool requestIdToken = true;
        public bool requestServerAuthCode = false;
        
        [UnityEngine.Header("AWS Cognito Integration")]
        public bool enableCognitoIntegration = true;
        public string cognitoUserPoolId = "";
        public string cognitoClientId = "";
        public string cognitoRegion = "us-east-1";
        
        [UnityEngine.Header("Authentication Options")]
        public bool showAccountPicker = true;
        public bool forceSignIn = false;
        public bool enableSilentSignIn = true;
    }
    #endregion

    #region Request Models
    /// <summary>
    /// Google authentication request
    /// </summary>
    [System.Serializable]
    public class GoogleAuthRequest
    {
        public bool ShowAccountPicker { get; set; } = true;
        public bool RequestIdToken { get; set; } = true;
        public bool RequestServerAuthCode { get; set; } = false;
        public string[] Scopes { get; set; } = { "email", "profile" };
        public string GoogleClientId { get; set; }
    }
    #endregion

    #region Response Models
    /// <summary>
    /// Authentication result
    /// </summary>
    [System.Serializable]
    public class AuthResult
    {
        public bool Success { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        
        // Google authentication data
        public string GoogleIdToken { get; set; }
        public string GoogleAccessToken { get; set; }
        public string GoogleServerAuthCode { get; set; }
        public string GoogleEmail { get; set; }
        public string GoogleDisplayName { get; set; }
        public string GooglePhotoUrl { get; set; }
        
        // AWS Cognito data (after integration)
        public string CognitoAccessToken { get; set; }
        public string CognitoIdToken { get; set; }
        public string CognitoRefreshToken { get; set; }
        public string CognitoUserId { get; set; }
        
        // User information
        public UserProfile UserProfile { get; set; }
        public DateTime Timestamp { get; set; }
    }

    /// <summary>
    /// User profile information
    /// </summary>
    [System.Serializable]
    public class UserProfile
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string PhotoUrl { get; set; }
        public bool EmailVerified { get; set; }
        public DateTime LastSignIn { get; set; }
        public AuthProvider Provider { get; set; }
    }

    /// <summary>
    /// Google service health information
    /// </summary>
    [System.Serializable]
    public class GoogleServiceHealth
    {
        public bool IsHealthy { get; set; }
        public string Version { get; set; }
        public DateTime LastActivity { get; set; }
        public AuthState CurrentAuthState { get; set; }
        public string[] AvailableOperations { get; set; }
    }
    #endregion

    #region Enums
    /// <summary>
    /// Authentication providers
    /// </summary>
    public enum AuthProvider
    {
        Google,
        Cognito,
        Anonymous
    }

    /// <summary>
    /// Authentication state
    /// </summary>
    public enum AuthState
    {
        SignedOut,
        SigningIn,
        SignedIn,
        Error
    }
    #endregion

    #region Error Codes
    /// <summary>
    /// Authentication error codes
    /// </summary>
    public static class AuthErrorCodes
    {
        public const string CANCELLED = "CANCELLED";
        public const string NETWORK_ERROR = "NETWORK_ERROR";
        public const string INVALID_CREDENTIALS = "INVALID_CREDENTIALS";
        public const string ACCOUNT_PICKER_FAILED = "ACCOUNT_PICKER_FAILED";
        public const string GOOGLE_AUTH_FAILED = "GOOGLE_AUTH_FAILED";
        public const string COGNITO_INTEGRATION_FAILED = "COGNITO_INTEGRATION_FAILED";
        public const string CONFIGURATION_ERROR = "CONFIGURATION_ERROR";
        public const string PLATFORM_NOT_SUPPORTED = "PLATFORM_NOT_SUPPORTED";
        public const string PERMISSION_DENIED = "PERMISSION_DENIED";
        public const string TOKEN_EXPIRED = "TOKEN_EXPIRED";
        public const string SILENT_SIGNIN_FAILED = "SILENT_SIGNIN_FAILED";
    }
    #endregion
}