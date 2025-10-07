using System;
using UnityEngine;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.Media
{
    /// <summary>
    /// MediaService - Comprehensive media operations for Unity
    /// Handles: Documents, Images, Videos, Audio, Camera, Processing
    /// </summary>
    public class MediaService : MonoBehaviour, IService
    {
        #region Service Properties
        public string ServiceName => "MediaService";
        public string Version => "1.0.0";
        public ServiceStatus Status { get; private set; }
        public event EventHandler<ServiceStatusChangedEventArgs> StatusChanged;
        #endregion

        #region Configuration
        private MediaConfiguration _config;
        private bool _isInitialized = false;
        
        // Android native bridge class name
        private const string ANDROID_BRIDGE_CLASS = "com.elipsetech.elipse.media.MediaServiceBridge";
        private AndroidJavaObject _nativeBridge;
        #endregion

        #region Service Lifecycle
        public void Initialize()
        {
            if (_isInitialized) return;

            Status = ServiceStatus.Initializing;
            OnStatusChanged("Initializing MediaService...");

            try
            {
                SetupNativeBridge();
                _isInitialized = true;
                Status = ServiceStatus.Ready;
                OnStatusChanged("MediaService initialized successfully");
            }
            catch (Exception ex)
            {
                Status = ServiceStatus.Error;
                OnStatusChanged($"MediaService initialization failed: {ex.Message}");
                Debug.LogError($"MediaService initialization error: {ex}");
            }
        }

        public void Start()
        {
            if (!_isInitialized)
            {
                Initialize();
            }

            Status = ServiceStatus.Running;
            OnStatusChanged("MediaService started");
        }

        public void Stop()
        {
            Status = ServiceStatus.Stopping;
            CleanupResources();
            Status = ServiceStatus.Stopped;
            OnStatusChanged("MediaService stopped");
        }

        public void Configure(ServiceConfiguration config)
        {
            _config = config as MediaConfiguration ?? new MediaConfiguration();
        }
        #endregion

        #region Document Operations
        /// <summary>
        /// Pick a single document/file
        /// </summary>
        public void PickDocument(DocumentRequest request, Action<MediaResult> callback)
        {
            PickDocument(request, callback, null);
        }

        /// <summary>
        /// Pick a single document/file with progress callback
        /// </summary>
        public void PickDocument(DocumentRequest request, Action<MediaResult> callback, Action<MediaProgress> progressCallback)
        {
            ValidateAndExecute(() => {
                if (Application.platform != RuntimePlatform.Android)
                {
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "PLATFORM_NOT_SUPPORTED", 
                        ErrorMessage = "MediaService only works on Android" 
                    });
                    return;
                }

                try
                {
                    using (AndroidJavaClass bridgeClass = new AndroidJavaClass(ANDROID_BRIDGE_CLASS))
                    {
                        AndroidJavaObject bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                        
                        string mimeType = request.MimeTypes != null && request.MimeTypes.Length > 0 
                            ? string.Join(",", request.MimeTypes) 
                            : "*/*";
                            
                        // Enhanced call with new parameters
                        bridgeInstance.Call("pickDocumentWithOptions", 
                                          gameObject.name, 
                                          "OnDocumentPickerResult", 
                                          mimeType,
                                          request.GenerateThumbnails,
                                          request.ExtractMetadata,
                                          (int)request.ThumbnailSize);
                        
                        // Store callbacks for later use
                        _currentCallback = callback;
                        _currentProgressCallback = progressCallback;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"MediaService Error: {e.Message}");
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "LAUNCH_ERROR", 
                        ErrorMessage = e.Message 
                    });
                }
            });
        }

        /// <summary>
        /// Pick multiple documents/files
        /// </summary>
        public void PickMultipleDocuments(MultiDocumentRequest request, Action<MediaResult[]> callback)
        {
            ValidateAndExecute(() => {
                if (Application.platform != RuntimePlatform.Android)
                {
                    callback?.Invoke(new MediaResult[] 
                    { 
                        new MediaResult 
                        { 
                            Success = false, 
                            ErrorCode = "PLATFORM_NOT_SUPPORTED", 
                            ErrorMessage = "MediaService only works on Android" 
                        }
                    });
                    return;
                }

                try
                {
                    using (AndroidJavaClass bridgeClass = new AndroidJavaClass(ANDROID_BRIDGE_CLASS))
                    {
                        AndroidJavaObject bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                        
                        // Convert C# string array to Java string array
                        string[] mimeTypes = request.MimeTypes ?? new string[] { "*/*" };
                        AndroidJavaObject javaStringArray = new AndroidJavaObject("java.lang.String", mimeTypes.Length);
                        for (int i = 0; i < mimeTypes.Length; i++)
                        {
                            javaStringArray.Set(i, mimeTypes[i]);
                        }
                        
                        bridgeInstance.Call("pickMultipleDocuments", 
                                          gameObject.name, 
                                          "OnMultipleDocumentPickerResult", 
                                          mimeTypes,
                                          request.MaxFiles,
                                          request.MaxFileSize,
                                          request.AllowMixedTypes);
                        
                        // Store callback for later use
                        _currentMultipleCallback = callback;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"MediaService PickMultipleDocuments Error: {e.Message}");
                    callback?.Invoke(new MediaResult[] 
                    { 
                        new MediaResult 
                        { 
                            Success = false, 
                            ErrorCode = "LAUNCH_ERROR", 
                            ErrorMessage = e.Message 
                        }
                    });
                }
            });
        }

        /// <summary>
        /// Pick specific document types with predefined settings
        /// </summary>
        public void PickPDF(Action<MediaResult> callback) => PickDocument(
            new DocumentRequest { MimeTypes = new[] { "application/pdf" }, Title = "Select PDF" }, callback);

        public void PickImage(Action<MediaResult> callback) => PickDocument(
            new DocumentRequest { MimeTypes = new[] { "image/*" }, Title = "Select Image" }, callback);

        public void PickVideo(Action<MediaResult> callback) => PickDocument(
            new DocumentRequest { MimeTypes = new[] { "video/*" }, Title = "Select Video" }, callback);

        public void PickAudio(Action<MediaResult> callback) => PickDocument(
            new DocumentRequest { MimeTypes = new[] { "audio/*" }, Title = "Select Audio" }, callback);
        #endregion

        #region Camera Operations (Placeholder)
        /// <summary>
        /// Capture photo using device camera
        /// </summary>
        public void CapturePhoto(PhotoCaptureRequest request, Action<MediaResult> callback)
        {
            ValidateAndExecute(() => {
                if (Application.platform != RuntimePlatform.Android)
                {
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "PLATFORM_NOT_SUPPORTED", 
                        ErrorMessage = "Camera operations only work on Android" 
                    });
                    return;
                }

                try
                {
                    using (AndroidJavaClass bridgeClass = new AndroidJavaClass(ANDROID_BRIDGE_CLASS))
                    {
                        AndroidJavaObject bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                        
                        // Convert PhotoCaptureRequest to parameters
                        string photoQuality = request.Quality.ToString().ToLower();
                        string cameraFacing = request.CameraFacing.ToString().ToLower();
                        bool saveToGallery = request.SaveToGallery;
                        
                        bridgeInstance.Call("capturePhoto", gameObject.name, "OnCameraResult", 
                                          photoQuality, cameraFacing, saveToGallery);
                        
                        // Store callback for later use
                        _currentCallback = callback;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"MediaService CapturePhoto Error: {e.Message}");
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "CAMERA_LAUNCH_ERROR", 
                        ErrorMessage = e.Message 
                    });
                }
            });
        }

        /// <summary>
        /// Capture video using device camera
        /// </summary>
        public void CaptureVideo(VideoCaptureRequest request, Action<MediaResult> callback)
        {
            ValidateAndExecute(() => {
                if (Application.platform != RuntimePlatform.Android)
                {
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "PLATFORM_NOT_SUPPORTED", 
                        ErrorMessage = "Camera operations only work on Android" 
                    });
                    return;
                }

                try
                {
                    using (AndroidJavaClass bridgeClass = new AndroidJavaClass(ANDROID_BRIDGE_CLASS))
                    {
                        AndroidJavaObject bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                        
                        // Convert VideoCaptureRequest to parameters
                        string videoQuality = request.Quality.ToString().ToLower();
                        string cameraFacing = request.CameraFacing.ToString().ToLower();
                        int maxDuration = request.MaxDurationSeconds;
                        bool saveToGallery = request.SaveToGallery;
                        
                        bridgeInstance.Call("captureVideo", gameObject.name, "OnCameraResult", 
                                          videoQuality, cameraFacing, maxDuration, saveToGallery);
                        
                        // Store callback for later use
                        _currentCallback = callback;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"MediaService CaptureVideo Error: {e.Message}");
                    callback?.Invoke(new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "CAMERA_LAUNCH_ERROR", 
                        ErrorMessage = e.Message 
                    });
                }
            });
        }

        /// <summary>
        /// Scan document using camera
        /// </summary>
        public void ScanDocument(DocumentScanRequest request, Action<MediaResult> callback)
        {
            ValidateAndExecute(() => {
                // TODO: Implement document scanning
                Debug.LogWarning("ScanDocument not yet implemented");
                callback?.Invoke(new MediaResult { Success = false, ErrorCode = "NOT_IMPLEMENTED" });
            });
        }
        #endregion

        #region Utility Methods
        /// <summary>
        /// Clean up temporary files and resources
        /// </summary>
        public void Cleanup()
        {
            try
            {
                if (Application.platform == RuntimePlatform.Android && _nativeBridge != null)
                {
                    _nativeBridge.Call("cleanup");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"MediaService Cleanup Error: {e.Message}");
            }
        }

        /// <summary>
        /// Get service health information
        /// </summary>
        public MediaServiceHealth GetServiceHealth()
        {
            return new MediaServiceHealth
            {
                IsHealthy = Status == ServiceStatus.Running,
                Version = Version,
                LastActivity = DateTime.Now,
                AvailableOperations = GetAvailableOperations()
            };
        }
        #endregion

        #region Private Methods
        private Action<MediaResult> _currentCallback;
        private Action<MediaResult[]> _currentMultipleCallback;
        private Action<MediaProgress> _currentProgressCallback;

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
                    Debug.Log("MediaService: Android native bridge initialized");
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"MediaService: Failed to initialize Android bridge: {ex.Message}");
                    // Continue without native bridge for editor testing
                }
            }
        }

        private void ValidateAndExecute(Action operation)
        {
            if (Status != ServiceStatus.Running && Status != ServiceStatus.Ready)
            {
                Debug.LogWarning("MediaService is not running. Call Start() first.");
                return;
            }

            try
            {
                operation.Invoke();
            }
            catch (Exception ex)
            {
                Debug.LogError($"MediaService operation failed: {ex.Message}");
            }
        }

        private void CleanupResources()
        {
            Cleanup();
            _nativeBridge?.Dispose();
            _nativeBridge = null;
        }

        private void OnStatusChanged(string message)
        {
            Debug.Log($"MediaService: {message}");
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
                "PickDocument", "PickMultipleDocuments", "PickPDF", "PickImage", "PickVideo", "PickAudio",
                "CapturePhoto", "CaptureVideo", "ScanDocument"
            };
        }

        /// <summary>
        /// Called by Android native bridge with result
        /// </summary>
        public void OnDocumentPickerResult(string jsonResult)
        {
            try
            {
                MediaResult result = ParseResult(jsonResult);
                _currentCallback?.Invoke(result);
            }
            catch (Exception e)
            {
                Debug.LogError($"MediaService Parse Error: {e.Message}");
                _currentCallback?.Invoke(new MediaResult 
                { 
                    Success = false, 
                    ErrorCode = "PARSE_ERROR", 
                    ErrorMessage = e.Message 
                });
            }
            finally
            {
                _currentCallback = null;
            }
        }

        /// <summary>
        /// Called from Android when camera operation completes
        /// </summary>
        public void OnCameraResult(string jsonResult)
        {
            try
            {
                MediaResult result = ParseResult(jsonResult);
                _currentCallback?.Invoke(result);
            }
            catch (Exception e)
            {
                Debug.LogError($"MediaService Camera Parse Error: {e.Message}");
                _currentCallback?.Invoke(new MediaResult 
                { 
                    Success = false, 
                    ErrorCode = "PARSE_ERROR", 
                    ErrorMessage = e.Message 
                });
            }
            finally
            {
                _currentCallback = null;
            }
        }

        /// <summary>
        /// Called by Android native bridge with multiple document results
        /// </summary>
        public void OnMultipleDocumentPickerResult(string jsonResult)
        {
            try
            {
                MediaResult[] results = ParseMultipleResults(jsonResult);
                _currentMultipleCallback?.Invoke(results);
            }
            catch (Exception e)
            {
                Debug.LogError($"MediaService Multiple Parse Error: {e.Message}");
                _currentMultipleCallback?.Invoke(new MediaResult[] 
                { 
                    new MediaResult 
                    { 
                        Success = false, 
                        ErrorCode = "PARSE_ERROR", 
                        ErrorMessage = e.Message 
                    }
                });
            }
            finally
            {
                _currentMultipleCallback = null;
            }
        }

        /// <summary>
        /// Called by Android native bridge with progress updates
        /// </summary>
        public void OnProgressUpdate(string jsonProgress)
        {
            try
            {
                var progress = ParseProgress(jsonProgress);
                _currentProgressCallback?.Invoke(progress);
            }
            catch (Exception e)
            {
                Debug.LogError($"MediaService Progress Parse Error: {e.Message}");
            }
        }

        /// <summary>
        /// Parse JSON result from Android native bridge
        /// </summary>
        private MediaResult ParseResult(string json)
        {
            try
            {
                var response = JsonUtility.FromJson<AndroidResponse>(json);
                
                if (response.status == "SUCCESS")
                {
                    var data = JsonUtility.FromJson<AndroidFileData>(response.data);
                    return new MediaResult
                    {
                        Success = true,
                        Path = data.path,
                        Name = data.name,
                        Size = data.size,
                        Hash = data.hash,
                        ThumbnailPath = data.thumbnailPath,
                        Metadata = ParseMetadata(data.metadata),
                        Timestamp = DateTime.FromBinary(response.timestamp)
                    };
                }
                else if (response.status == "CANCELLED")
                {
                    return new MediaResult
                    {
                        Success = false,
                        ErrorCode = "CANCELLED",
                        ErrorMessage = "User cancelled file selection"
                    };
                }
                else if (response.status == "ERROR")
                {
                    var error = JsonUtility.FromJson<AndroidErrorData>(response.data);
                    return new MediaResult
                    {
                        Success = false,
                        ErrorCode = error.errorCode,
                        ErrorMessage = error.errorMessage
                    };
                }
                else
                {
                    return new MediaResult
                    {
                        Success = false,
                        ErrorCode = "UNKNOWN_STATUS",
                        ErrorMessage = $"Unknown status: {response.status}"
                    };
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to parse result JSON: {e.Message}");
            }
        }

        /// <summary>
        /// Parse JSON result for multiple files from Android native bridge
        /// </summary>
        private MediaResult[] ParseMultipleResults(string json)
        {
            try
            {
                var response = JsonUtility.FromJson<AndroidResponse>(json);
                
                if (response.status == "SUCCESS")
                {
                    // Parse the data as a JSON array of files
                    string dataJson = response.data;
                    
                    // Since Unity's JsonUtility doesn't support arrays directly, we need to wrap it
                    string wrappedJson = "{\"files\":" + dataJson + "}";
                    var fileArray = JsonUtility.FromJson<AndroidMultipleFileData>(wrappedJson);
                    var results = new MediaResult[fileArray.files.Length];
                    
                    for (int i = 0; i < fileArray.files.Length; i++)
                    {
                        var file = fileArray.files[i];
                        results[i] = new MediaResult
                        {
                            Success = true,
                            Path = file.path,
                            Name = file.name,
                            Size = file.size,
                            Hash = file.hash,
                            Timestamp = DateTime.FromBinary(response.timestamp)
                        };
                    }
                    
                    return results;
                }
                else if (response.status == "CANCELLED")
                {
                    return new MediaResult[]
                    {
                        new MediaResult
                        {
                            Success = false,
                            ErrorCode = "CANCELLED",
                            ErrorMessage = "User cancelled file selection"
                        }
                    };
                }
                else if (response.status == "ERROR")
                {
                    var error = JsonUtility.FromJson<AndroidErrorData>(response.data);
                    return new MediaResult[]
                    {
                        new MediaResult
                        {
                            Success = false,
                            ErrorCode = error.errorCode,
                            ErrorMessage = error.errorMessage
                        }
                    };
                }
                else
                {
                    return new MediaResult[]
                    {
                        new MediaResult
                        {
                            Success = false,
                            ErrorCode = "UNKNOWN_STATUS",
                            ErrorMessage = $"Unknown status: {response.status}"
                        }
                    };
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to parse multiple results JSON: {e.Message}");
            }
        }

        /// <summary>
        /// Parse progress update from Android native bridge
        /// </summary>
        private MediaProgress ParseProgress(string json)
        {
            try
            {
                return JsonUtility.FromJson<MediaProgress>(json);
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to parse progress JSON: {e.Message}");
            }
        }

        /// <summary>
        /// Parse metadata from Android file data
        /// </summary>
        private MediaMetadata ParseMetadata(string metadataJson)
        {
            if (string.IsNullOrEmpty(metadataJson))
                return new MediaMetadata();

            try
            {
                return JsonUtility.FromJson<MediaMetadata>(metadataJson);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Failed to parse metadata: {e.Message}");
                return new MediaMetadata();
            }
        }
        #endregion

        #region Internal JSON Classes
        [System.Serializable]
        internal class AndroidResponse
        {
            public string status;
            public string data;
            public long timestamp;
        }

        [System.Serializable]
        internal class AndroidFileData
        {
            public string path;
            public string name;
            public long size;
            public string hash;
            public string thumbnailPath;
            public string metadata;
        }

        [System.Serializable]
        internal class AndroidErrorData
        {
            public string errorCode;
            public string errorMessage;
        }

        [System.Serializable]
        internal class AndroidMultipleFileData
        {
            public AndroidFileData[] files;
        }
        #endregion
    }
}