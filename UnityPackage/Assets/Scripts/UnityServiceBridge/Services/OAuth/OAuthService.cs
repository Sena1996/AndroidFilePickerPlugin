using System;
using UnityEngine;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.OAuth
{
    /// <summary>
    /// OAuth configuration class
    /// </summary>
    [Serializable]
    public class OAuthConfiguration : ServiceConfiguration
    {
        public string googleClientId;
        public string[] oauthScopes = { "openid", "profile", "email" };
        public bool enableCustomTabs = true;
    }
    
    /// <summary>
    /// OAuth Service for Google authentication
    /// Integrates with the UnityServiceBridge architecture
    /// </summary>
    public class OAuthService : IService
    {
        private OAuthManager oauthManager;
        private ServiceStatus status = ServiceStatus.Uninitialized;
        private OAuthConfiguration configuration;
        
        /// <summary>
        /// Service name for registration
        /// </summary>
        public string ServiceName => "OAuth";
        
        /// <summary>
        /// Service version
        /// </summary>
        public string Version => "1.0.0";
        
        /// <summary>
        /// Current service status
        /// </summary>
        public ServiceStatus Status => status;
        
        /// <summary>
        /// Status changed event
        /// </summary>
        public event EventHandler<ServiceStatusChangedEventArgs> StatusChanged;
        
        /// <summary>
        /// Events for OAuth results
        /// </summary>
        public event Action<OAuthResult> OnAuthenticationResult;
        
        /// <summary>
        /// Initialize the service
        /// </summary>
        public void Initialize()
        {
            try
            {
                SetStatus(ServiceStatus.Initializing);
                
                // Ensure OAuthManager exists in the scene
                EnsureOAuthManager();
                
                if (oauthManager != null)
                {
                    SetStatus(ServiceStatus.Ready);
                    Debug.Log("[OAuthService] OAuth service initialized");
                }
                else
                {
                    SetStatus(ServiceStatus.Error);
                    Debug.LogError("[OAuthService] Failed to initialize OAuthManager");
                }
            }
            catch (Exception e)
            {
                SetStatus(ServiceStatus.Error);
                Debug.LogError($"[OAuthService] Failed to initialize: {e.Message}");
            }
        }
        
        /// <summary>
        /// Configure the service
        /// </summary>
        public void Configure(ServiceConfiguration config)
        {
            if (config is OAuthConfiguration oauthConfig)
            {
                configuration = oauthConfig;
                
                if (oauthManager != null)
                {
                    oauthManager.SetGoogleClientId(oauthConfig.googleClientId);
                    oauthManager.SetOAuthScopes(oauthConfig.oauthScopes);
                }
                
                Debug.Log("[OAuthService] Service configured");
            }
            else
            {
                Debug.LogWarning("[OAuthService] Invalid configuration type provided");
            }
        }
        
        /// <summary>
        /// Start the OAuth service
        /// </summary>
        public void Start()
        {
            try
            {
                if (status == ServiceStatus.Running)
                {
                    Debug.LogWarning("[OAuthService] Service already running");
                    return;
                }
                
                if (status != ServiceStatus.Ready)
                {
                    Debug.LogError("[OAuthService] Service not ready to start");
                    return;
                }
                
                if (oauthManager != null)
                {
                    // Subscribe to OAuth events
                    OAuthManager.OnAuthSuccess += HandleAuthSuccess;
                    OAuthManager.OnAuthError += HandleAuthError;
                    
                    SetStatus(ServiceStatus.Running);
                    Debug.Log("[OAuthService] OAuth service started");
                }
                else
                {
                    SetStatus(ServiceStatus.Error);
                    Debug.LogError("[OAuthService] OAuthManager not available");
                }
            }
            catch (Exception e)
            {
                SetStatus(ServiceStatus.Error);
                Debug.LogError($"[OAuthService] Failed to start: {e.Message}");
            }
        }
        
        /// <summary>
        /// Stop the OAuth service
        /// </summary>
        public void Stop()
        {
            try
            {
                if (status != ServiceStatus.Running)
                {
                    return;
                }
                
                SetStatus(ServiceStatus.Stopping);
                
                // Unsubscribe from events
                OAuthManager.OnAuthSuccess -= HandleAuthSuccess;
                OAuthManager.OnAuthError -= HandleAuthError;
                
                SetStatus(ServiceStatus.Stopped);
                Debug.Log("[OAuthService] OAuth service stopped");
            }
            catch (Exception e)
            {
                SetStatus(ServiceStatus.Error);
                Debug.LogError($"[OAuthService] Error stopping service: {e.Message}");
            }
        }
        
        /// <summary>
        /// Set service status and notify listeners
        /// </summary>
        private void SetStatus(ServiceStatus newStatus)
        {
            var oldStatus = status;
            status = newStatus;
            
            StatusChanged?.Invoke(this, new ServiceStatusChangedEventArgs
            {
                OldStatus = oldStatus,
                NewStatus = newStatus,
                Message = $"OAuth service status changed from {oldStatus} to {newStatus}"
            });
        }
        
        /// <summary>
        /// Get service status information
        /// </summary>
        public string GetStatus()
        {
            return $"{{\"serviceName\":\"{ServiceName}\",\"isRunning\":{IsRunning.ToString().ToLower()},\"hasManager\":{(oauthManager != null).ToString().ToLower()}}}";
        }
        
        /// <summary>
        /// Sign in with Google
        /// </summary>
        /// <param name="callback">Callback for authentication result</param>
        public void SignInWithGoogle(Action<OAuthResult> callback)
        {
            if (status != ServiceStatus.Running)
            {
                callback?.Invoke(OAuthResult.CreateError(OAuthErrorCodes.NOT_INITIALIZED, "OAuth service not running"));
                return;
            }
            
            if (oauthManager == null)
            {
                callback?.Invoke(OAuthResult.CreateError(OAuthErrorCodes.NOT_INITIALIZED, "OAuth manager not available"));
                return;
            }
            
            try
            {
                Debug.Log("[OAuthService] Starting Google sign-in");
                
                oauthManager.SignInWithGoogle(
                    authCode => callback?.Invoke(OAuthResult.CreateSuccess(authCode)),
                    error => callback?.Invoke(OAuthResult.CreateError(OAuthErrorCodes.UNKNOWN_ERROR, error))
                );
            }
            catch (Exception e)
            {
                Debug.LogError($"[OAuthService] Error starting sign-in: {e.Message}");
                callback?.Invoke(OAuthResult.CreateError(OAuthErrorCodes.UNKNOWN_ERROR, e.Message));
            }
        }
        
        /// <summary>
        /// Configure Google OAuth client ID
        /// </summary>
        /// <param name="clientId">Google OAuth Client ID</param>
        public void SetGoogleClientId(string clientId)
        {
            if (oauthManager != null)
            {
                oauthManager.SetGoogleClientId(clientId);
                Debug.Log("[OAuthService] Google Client ID updated");
            }
            else
            {
                Debug.LogError("[OAuthService] Cannot set client ID - OAuth manager not available");
            }
        }
        
        /// <summary>
        /// Configure OAuth scopes
        /// </summary>
        /// <param name="scopes">Array of OAuth scopes</param>
        public void SetOAuthScopes(string[] scopes)
        {
            if (oauthManager != null)
            {
                oauthManager.SetOAuthScopes(scopes);
                Debug.Log($"[OAuthService] OAuth scopes updated: {string.Join(", ", scopes)}");
            }
            else
            {
                Debug.LogError("[OAuthService] Cannot set scopes - OAuth manager not available");
            }
        }
        
        /// <summary>
        /// Check if Custom Tabs are available
        /// </summary>
        /// <returns>True if Custom Tabs are supported</returns>
        public bool IsCustomTabsAvailable()
        {
            return oauthManager?.IsCustomTabsAvailable() ?? false;
        }
        
        /// <summary>
        /// Get OAuth configuration information
        /// </summary>
        /// <returns>JSON string with OAuth config</returns>
        public string GetOAuthInfo()
        {
            return oauthManager?.GetOAuthInfo() ?? "{\"error\":\"OAuth manager not available\"}";
        }
        
        /// <summary>
        /// Ensure OAuthManager exists in the scene
        /// </summary>
        private void EnsureOAuthManager()
        {
            // Try to find existing OAuthManager
            oauthManager = OAuthManager.Instance;
            
            if (oauthManager == null)
            {
                // Create OAuthManager GameObject
                GameObject oauthGO = new GameObject("OAuthManager");
                oauthManager = oauthGO.AddComponent<OAuthManager>();
                
                Debug.Log("[OAuthService] Created OAuthManager");
            }
        }
        
        /// <summary>
        /// Handle successful authentication
        /// </summary>
        private void HandleAuthSuccess(string authCode)
        {
            var result = OAuthResult.CreateSuccess(authCode);
            OnAuthenticationResult?.Invoke(result);
            Debug.Log("[OAuthService] Authentication successful");
        }
        
        /// <summary>
        /// Handle authentication error
        /// </summary>
        private void HandleAuthError(string errorMessage)
        {
            var result = OAuthResult.CreateError(OAuthErrorCodes.UNKNOWN_ERROR, errorMessage);
            OnAuthenticationResult?.Invoke(result);
            Debug.LogError($"[OAuthService] Authentication failed: {errorMessage}");
        }
    }
}