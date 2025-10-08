using System;
using UnityEngine;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.Google
{
    /// <summary>
    /// Google service for authentication and Google services integration
    /// Integrates Google authentication with AWS Cognito
    /// Uses Android Credential Manager for native account picker
    /// </summary>
    public class GoogleService : MonoBehaviour, IService
    {
        #region Service Properties
        public string ServiceName => "GoogleService";
        public string Version => "1.0.0";
        public ServiceStatus Status { get; private set; }
        public event EventHandler<ServiceStatusChangedEventArgs> StatusChanged;
        #endregion

        #region Configuration
        private GoogleConfiguration _config;
        private bool _isInitialized = false;
        
        // Android native bridge class name - Enhanced version with fallback support
        private const string ANDROID_BRIDGE_CLASS = "com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced";
        private AndroidJavaObject _nativeBridge;
        #endregion

        #region Authentication State
        public AuthState CurrentAuthState { get; private set; } = AuthState.SignedOut;
        public UserProfile CurrentUser { get; private set; }
        
        // Events
        public event EventHandler<AuthResult> AuthenticationCompleted;
        public event EventHandler<AuthState> AuthStateChanged;
        #endregion

        #region Service Lifecycle
        public void Initialize()
        {
            if (_isInitialized) return;

            Status = ServiceStatus.Initializing;
            OnStatusChanged("Initializing GoogleService...");

            try
            {
                SetupNativeBridge();
                _isInitialized = true;
                Status = ServiceStatus.Ready;
                OnStatusChanged("GoogleService initialized successfully");
            }
            catch (Exception ex)
            {
                Status = ServiceStatus.Error;
                OnStatusChanged($"GoogleService initialization failed: {ex.Message}");
                Debug.LogError($"GoogleService initialization error: {ex}");
            }
        }

        public void Start()
        {
            if (!_isInitialized)
            {
                Initialize();
            }

            // Ensure config is initialized
            if (_config == null)
            {
                _config = new GoogleConfiguration();
                Debug.LogWarning("GoogleService: No configuration provided, using defaults");
            }

            Status = ServiceStatus.Running;
            OnStatusChanged("GoogleService started");

            // Attempt silent sign-in if enabled
            if (_config.enableSilentSignIn)
            {
                SilentSignIn();
            }
        }

        public void Stop()
        {
            Status = ServiceStatus.Stopping;
            
            // Sign out current user
            if (CurrentAuthState == AuthState.SignedIn)
            {
                SignOut();
            }

            CleanupResources();
            Status = ServiceStatus.Stopped;
            OnStatusChanged("GoogleService stopped");
        }

        public void Configure(ServiceConfiguration config)
        {
            _config = config as GoogleConfiguration ?? new GoogleConfiguration();
            Debug.Log($"GoogleService: Configured with Google Auth: {_config.enableGoogleAuth}, Cognito: {_config.enableCognitoIntegration}");
        }
        #endregion

        #region Google Authentication Methods
        /// <summary>
        /// Sign in with Google using device account picker
        /// Integrates with your existing AWS Cognito setup
        /// </summary>
        /// <param name="request">Authentication request parameters</param>
        /// <param name="callback">Callback with authentication result</param>
        public void SignInWithGoogle(GoogleAuthRequest request, Action<AuthResult> callback)
        {
            ValidateAndExecute(() => {
                if (CurrentAuthState == AuthState.SigningIn)
                {
                    callback?.Invoke(new AuthResult 
                    { 
                        Success = false, 
                        ErrorCode = AuthErrorCodes.CANCELLED,
                        ErrorMessage = "Sign-in already in progress" 
                    });
                    return;
                }

                if (Application.platform != RuntimePlatform.Android)
                {
                    callback?.Invoke(new AuthResult 
                    { 
                        Success = false, 
                        ErrorCode = AuthErrorCodes.PLATFORM_NOT_SUPPORTED,
                        ErrorMessage = "Google authentication is currently supported on Android only. iOS support coming in future update." 
                    });
                    return;
                }

                ChangeAuthState(AuthState.SigningIn);

                try
                {
                    // Store callback for Android bridge response
                    _pendingAuthCallback = callback;

                    // Use configured client ID or request override
                    string clientId = !string.IsNullOrEmpty(request.GoogleClientId) 
                        ? request.GoogleClientId 
                        : _config.googleClientId;

                    if (string.IsNullOrEmpty(clientId))
                    {
                        throw new Exception("Google Client ID not configured");
                    }

                    // Call Android bridge
                    _nativeBridge.Call("signInWithGoogle",
                        gameObject.name,
                        clientId,
                        request.ShowAccountPicker,
                        request.RequestIdToken,
                        request.RequestServerAuthCode,
                        string.Join(",", request.Scopes)
                    );
                }
                catch (Exception ex)
                {
                    ChangeAuthState(AuthState.Error);
                    callback?.Invoke(new AuthResult 
                    { 
                        Success = false, 
                        ErrorCode = AuthErrorCodes.GOOGLE_AUTH_FAILED,
                        ErrorMessage = ex.Message 
                    });
                    _pendingAuthCallback = null;
                }
            });
        }

        /// <summary>
        /// Sign in with Google using default configuration
        /// </summary>
        /// <param name="callback">Callback with authentication result</param>
        public void SignInWithGoogle(Action<AuthResult> callback)
        {
            var request = new GoogleAuthRequest
            {
                ShowAccountPicker = _config.showAccountPicker,
                RequestIdToken = _config.requestIdToken,
                RequestServerAuthCode = _config.requestServerAuthCode,
                GoogleClientId = _config.googleClientId
            };

            SignInWithGoogle(request, callback);
        }

        /// <summary>
        /// Attempt silent sign-in (check for existing credentials)
        /// </summary>
        public void SilentSignIn()
        {
            ValidateAndExecute(() => {
                if (Application.platform != RuntimePlatform.Android)
                    return;

                if (string.IsNullOrEmpty(_config.googleClientId))
                {
                    Debug.LogWarning("GoogleService: Cannot perform silent sign-in - Google Client ID not configured");
                    return;
                }

                try
                {
                    _nativeBridge?.Call("silentSignIn", gameObject.name, _config.googleClientId);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"GoogleService: Silent sign-in failed - {ex.Message}");
                }
            });
        }

        /// <summary>
        /// Sign out current user
        /// </summary>
        public void SignOut()
        {
            try
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    _nativeBridge?.Call("signOut");
                }

                CurrentUser = null;
                ChangeAuthState(AuthState.SignedOut);
                Debug.Log("GoogleService: User signed out");
            }
            catch (Exception ex)
            {
                Debug.LogError($"GoogleService: Sign out failed - {ex.Message}");
            }
        }

        /// <summary>
        /// Get current authentication status
        /// </summary>
        /// <returns>Current auth result with tokens</returns>
        public AuthResult GetCurrentAuth()
        {
            if (CurrentAuthState != AuthState.SignedIn || CurrentUser == null)
            {
                return new AuthResult 
                { 
                    Success = false, 
                    ErrorCode = AuthErrorCodes.CANCELLED,
                    ErrorMessage = "User not signed in" 
                };
            }

            return new AuthResult
            {
                Success = true,
                UserProfile = CurrentUser,
                Timestamp = DateTime.Now
            };
        }

        /// <summary>
        /// Check if user is currently signed in
        /// </summary>
        /// <returns>True if user is signed in</returns>
        public bool IsSignedIn()
        {
            return CurrentAuthState == AuthState.SignedIn && CurrentUser != null;
        }

        /// <summary>
        /// Get device Google authentication capabilities
        /// </summary>
        public string GetAuthCapabilities()
        {
            try
            {
                if (Application.platform == RuntimePlatform.Android && _nativeBridge != null)
                {
                    return _nativeBridge.Call<string>("getAuthCapabilities");
                }
                return "{\"error\":\"Android bridge not available\"}";
            }
            catch (Exception ex)
            {
                Debug.LogError($"GoogleService: Failed to get auth capabilities - {ex.Message}");
                return "{\"error\":\"" + ex.Message + "\"}";
            }
        }

        /// <summary>
        /// Get service health information
        /// </summary>
        public GoogleServiceHealth GetServiceHealth()
        {
            return new GoogleServiceHealth
            {
                IsHealthy = Status == ServiceStatus.Running,
                Version = Version,
                LastActivity = DateTime.Now,
                CurrentAuthState = CurrentAuthState,
                AvailableOperations = GetAvailableOperations()
            };
        }
        #endregion

        #region Private Methods
        private Action<AuthResult> _pendingAuthCallback;

        private void SetupNativeBridge()
        {
            if (Application.platform == RuntimePlatform.Android)
            {
                try
                {
                    using (AndroidJavaClass bridgeClass = new AndroidJavaClass(ANDROID_BRIDGE_CLASS))
                    {
                        _nativeBridge = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                    }
                    Debug.Log("GoogleService: Android native bridge initialized");
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"GoogleService: Failed to initialize Android bridge: {ex.Message}");
                    // Continue without native bridge for editor testing
                }
            }
        }

        private void ValidateAndExecute(Action operation)
        {
            if (Status != ServiceStatus.Running && Status != ServiceStatus.Ready)
            {
                Debug.LogWarning("GoogleService is not running. Call Start() first.");
                return;
            }

            try
            {
                operation.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogError($"GoogleService operation failed: {ex.Message}");
            }
        }

        private void CleanupResources()
        {
            _nativeBridge?.Dispose();
            _nativeBridge = null;
        }

        private void OnStatusChanged(string message)
        {
            Debug.Log($"GoogleService: {message}");
            StatusChanged?.Invoke(this, new ServiceStatusChangedEventArgs
            {
                OldStatus = Status,
                NewStatus = Status,
                Message = message
            });
        }

        private string[] GetAvailableOperations()
        {
            return new[]
            {
                "SignInWithGoogle", "SilentSignIn", "SignOut", "GetCurrentAuth", "IsSignedIn"
            };
        }

        private void ChangeAuthState(AuthState newState)
        {
            var oldState = CurrentAuthState;
            CurrentAuthState = newState;
            AuthStateChanged?.Invoke(this, newState);
            Debug.Log($"GoogleService: Auth state changed from {oldState} to {newState}");
        }

        private void IntegrateWithCognito(AuthResult googleResult)
        {
            // This method integrates with your existing AWS Cognito setup
            // You would call your existing Cognito authentication methods here
            // and pass the Google ID token to Cognito for federated authentication
            
            try
            {
                Debug.Log("GoogleService: Integrating with AWS Cognito...");
                
                // TODO: Replace this with your actual Cognito integration code
                // Example integration - replace with your existing Cognito calls:
                // 
                // CognitoHelper.AuthenticateWithGoogleToken(googleResult.GoogleIdToken, (cognitoResult) => {
                //     if (cognitoResult.Success) {
                //         googleResult.CognitoAccessToken = cognitoResult.AccessToken;
                //         googleResult.CognitoIdToken = cognitoResult.IdToken;
                //         googleResult.CognitoRefreshToken = cognitoResult.RefreshToken;
                //         googleResult.CognitoUserId = cognitoResult.UserId;
                //     }
                //     
                //     _pendingAuthCallback?.Invoke(googleResult);
                //     AuthenticationCompleted?.Invoke(this, googleResult);
                // });

                // For now, just return the Google result
                // You can integrate with your existing Cognito code here
                _pendingAuthCallback?.Invoke(googleResult);
                AuthenticationCompleted?.Invoke(this, googleResult);
            }
            catch (Exception ex)
            {
                Debug.LogError($"GoogleService: Cognito integration failed - {ex.Message}");
                googleResult.ErrorCode = AuthErrorCodes.COGNITO_INTEGRATION_FAILED;
                googleResult.ErrorMessage = ex.Message;
                googleResult.Success = false;
                
                _pendingAuthCallback?.Invoke(googleResult);
                AuthenticationCompleted?.Invoke(this, googleResult);
            }
        }
        #endregion

        #region Android Bridge Callbacks
        /// <summary>
        /// Called by Android bridge via UnitySendMessage when authentication succeeds
        /// </summary>
        public void OnGoogleAuthSuccess(string jsonResult)
        {
            try
            {
                var result = JsonUtility.FromJson<AuthResult>(jsonResult);
                result.Success = true;
                result.Timestamp = DateTime.Now;

                // Create user profile
                CurrentUser = new UserProfile
                {
                    UserId = result.GoogleEmail,
                    Email = result.GoogleEmail,
                    DisplayName = result.GoogleDisplayName,
                    PhotoUrl = result.GooglePhotoUrl,
                    EmailVerified = true,
                    LastSignIn = DateTime.Now,
                    Provider = AuthProvider.Google
                };

                result.UserProfile = CurrentUser;
                ChangeAuthState(AuthState.SignedIn);

                // If Cognito integration is enabled, exchange tokens
                if (_config.enableCognitoIntegration)
                {
                    IntegrateWithCognito(result);
                }
                else
                {
                    _pendingAuthCallback?.Invoke(result);
                    AuthenticationCompleted?.Invoke(this, result);
                }

                _pendingAuthCallback = null;
            }
            catch (Exception ex)
            {
                OnGoogleAuthError($"Failed to parse auth result: {ex.Message}");
            }
        }

        /// <summary>
        /// Called by Android bridge via UnitySendMessage when authentication fails
        /// </summary>
        public void OnGoogleAuthError(string errorMessage)
        {
            ChangeAuthState(AuthState.Error);
            
            var result = new AuthResult
            {
                Success = false,
                ErrorCode = AuthErrorCodes.GOOGLE_AUTH_FAILED,
                ErrorMessage = errorMessage,
                Timestamp = DateTime.Now
            };

            _pendingAuthCallback?.Invoke(result);
            AuthenticationCompleted?.Invoke(this, result);
            _pendingAuthCallback = null;
        }
        #endregion

        void OnDestroy()
        {
            Stop();
        }
    }
}