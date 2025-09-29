using System;
using UnityEngine;

namespace ElipseTechnology.Utils
{
    /// <summary>
    /// Secure File Picker for Unity Android
    /// Package: com.elipseTechnology.sena.devApp.template.utils
    /// </summary>
    public class FilePicker : MonoBehaviour
    {
        private static FilePicker _instance;
        private const string ANDROID_PACKAGE = "com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker";

        public static FilePicker Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("FilePicker");
                    _instance = go.AddComponent<FilePicker>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private Action<FileResult> currentCallback;
        
        /// <summary>
        /// Pick any file type
        /// </summary>
        /// <param name="mimeType">MIME type filter (e.g., "*/*", "image/*", "application/pdf")</param>
        /// <param name="callback">Result callback</param>
        public void PickFile(string mimeType, Action<FileResult> callback)
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                callback?.Invoke(new FileResult 
                { 
                    success = false, 
                    errorCode = "PLATFORM_NOT_SUPPORTED", 
                    errorMessage = "File picker only works on Android" 
                });
                return;
            }

            currentCallback = callback;

            try
            {
                using (AndroidJavaClass pluginClass = new AndroidJavaClass(ANDROID_PACKAGE))
                {
                    AndroidJavaObject pluginInstance = pluginClass.CallStatic<AndroidJavaObject>("getInstance");
                    pluginInstance.Call("pickFile", gameObject.name, "OnFilePickerResult", mimeType ?? "*/*");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"FilePicker Error: {e.Message}");
                callback?.Invoke(new FileResult 
                { 
                    success = false, 
                    errorCode = "LAUNCH_ERROR", 
                    errorMessage = e.Message 
                });
            }
        }

        /// <summary>
        /// Pick image files (JPEG, PNG, GIF, WebP)
        /// </summary>
        public void PickImage(Action<FileResult> callback) => PickFile("image/*", callback);

        /// <summary>
        /// Pick video files (MP4, AVI, MOV, etc.)
        /// </summary>
        public void PickVideo(Action<FileResult> callback) => PickFile("video/*", callback);

        /// <summary>
        /// Pick audio files (MP3, WAV, OGG, etc.)
        /// </summary>
        public void PickAudio(Action<FileResult> callback) => PickFile("audio/*", callback);

        /// <summary>
        /// Pick document files (PDF, DOC, XLS, etc.)
        /// </summary>
        public void PickDocument(Action<FileResult> callback) => PickFile("application/*", callback);

        /// <summary>
        /// Pick PDF files only
        /// </summary>
        public void PickPDF(Action<FileResult> callback) => PickFile("application/pdf", callback);

        /// <summary>
        /// Clean up temporary files
        /// </summary>
        public void Cleanup()
        {
            if (Application.platform != RuntimePlatform.Android) return;

            try
            {
                using (AndroidJavaClass pluginClass = new AndroidJavaClass(ANDROID_PACKAGE))
                {
                    AndroidJavaObject pluginInstance = pluginClass.CallStatic<AndroidJavaObject>("getInstance");
                    pluginInstance.Call("cleanup");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"FilePicker Cleanup Error: {e.Message}");
            }
        }

        /// <summary>
        /// Called by Android plugin with result
        /// </summary>
        /// <param name="jsonResult">JSON result from Android</param>
        public void OnFilePickerResult(string jsonResult)
        {
            try
            {
                FileResult result = ParseResult(jsonResult);
                currentCallback?.Invoke(result);
            }
            catch (Exception e)
            {
                Debug.LogError($"FilePicker Parse Error: {e.Message}");
                currentCallback?.Invoke(new FileResult 
                { 
                    success = false, 
                    errorCode = "PARSE_ERROR", 
                    errorMessage = e.Message 
                });
            }
            finally
            {
                currentCallback = null;
            }
        }

        /// <summary>
        /// Parse JSON result from Android plugin
        /// </summary>
        private FileResult ParseResult(string json)
        {
            try
            {
                var response = JsonUtility.FromJson<AndroidResponse>(json);
                
                if (response.status == "SUCCESS")
                {
                    var data = JsonUtility.FromJson<AndroidFileData>(response.data);
                    return new FileResult
                    {
                        success = true,
                        path = data.path,
                        name = data.name,
                        size = data.size,
                        hash = data.hash,
                        timestamp = response.timestamp
                    };
                }
                else if (response.status == "CANCELLED")
                {
                    return new FileResult
                    {
                        success = false,
                        errorCode = "CANCELLED",
                        errorMessage = "User cancelled file selection"
                    };
                }
                else if (response.status == "ERROR")
                {
                    var error = JsonUtility.FromJson<AndroidErrorData>(response.data);
                    return new FileResult
                    {
                        success = false,
                        errorCode = error.errorCode,
                        errorMessage = error.errorMessage
                    };
                }
                else
                {
                    return new FileResult
                    {
                        success = false,
                        errorCode = "UNKNOWN_STATUS",
                        errorMessage = $"Unknown status: {response.status}"
                    };
                }
            }
            catch (Exception e)
            {
                throw new Exception($"Failed to parse result JSON: {e.Message}");
            }
        }
    }

    /// <summary>
    /// File picker result
    /// </summary>
    [System.Serializable]
    public class FileResult
    {
        public bool success;           // true if file picked successfully
        public string path;            // Full path to the picked file
        public string name;            // File name
        public long size;              // File size in bytes
        public string hash;            // SHA-256 hash for verification
        public string errorCode;       // Error code if failed
        public string errorMessage;    // Error description
        public long timestamp;         // Selection timestamp
    }

    // Internal classes for JSON parsing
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
    }

    [System.Serializable]
    internal class AndroidErrorData
    {
        public string errorCode;
        public string errorMessage;
    }
}