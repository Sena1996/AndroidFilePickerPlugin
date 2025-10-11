using System;

namespace UnityServiceBridge.Services.OAuth
{
    /// <summary>
    /// OAuth authentication result
    /// </summary>
    [Serializable]
    public class OAuthResult
    {
        public bool Success { get; set; }
        public string AuthCode { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime Timestamp { get; set; }
        
        public OAuthResult()
        {
            Timestamp = DateTime.Now;
        }
        
        public static OAuthResult CreateSuccess(string authCode)
        {
            return new OAuthResult
            {
                Success = true,
                AuthCode = authCode
            };
        }
        
        public static OAuthResult CreateError(string errorCode, string errorMessage = null)
        {
            return new OAuthResult
            {
                Success = false,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage ?? errorCode
            };
        }
    }
    
    /// <summary>
    /// OAuth configuration
    /// </summary>
    [Serializable]
    public class OAuthConfig
    {
        public string GoogleClientId { get; set; }
        public string[] Scopes { get; set; }
        public string RedirectUri { get; set; }
        
        public OAuthConfig()
        {
            Scopes = new[] { "openid", "profile", "email" };
            RedirectUri = "com.elipsetech.elipse://oauth2callback";
        }
    }
    
    /// <summary>
    /// OAuth provider types
    /// </summary>
    public enum OAuthProvider
    {
        Google,
        Apple // For future iOS support
    }
    
    /// <summary>
    /// OAuth error codes
    /// </summary>
    public static class OAuthErrorCodes
    {
        public const string NOT_INITIALIZED = "NOT_INITIALIZED";
        public const string CANCELLED = "CANCELLED";
        public const string NETWORK_ERROR = "NETWORK_ERROR";
        public const string INVALID_CLIENT = "INVALID_CLIENT";
        public const string INVALID_GRANT = "INVALID_GRANT";
        public const string UNSUPPORTED_RESPONSE_TYPE = "UNSUPPORTED_RESPONSE_TYPE";
        public const string INVALID_SCOPE = "INVALID_SCOPE";
        public const string SERVER_ERROR = "SERVER_ERROR";
        public const string TEMPORARILY_UNAVAILABLE = "TEMPORARILY_UNAVAILABLE";
        public const string INVALID_REQUEST = "INVALID_REQUEST";
        public const string UNAUTHORIZED_CLIENT = "UNAUTHORIZED_CLIENT";
        public const string ACCESS_DENIED = "ACCESS_DENIED";
        public const string CUSTOM_TABS_NOT_AVAILABLE = "CUSTOM_TABS_NOT_AVAILABLE";
        public const string STATE_MISMATCH = "STATE_MISMATCH";
        public const string PLATFORM_NOT_SUPPORTED = "PLATFORM_NOT_SUPPORTED";
        public const string UNKNOWN_ERROR = "UNKNOWN_ERROR";
    }
}