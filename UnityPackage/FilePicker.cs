using System;
using UnityEngine;

/// <summary>
/// Secure File Picker for Unity Android
/// Created by Elipse - AndroidFilePickerPlugin
/// </summary>
public class FilePicker : MonoBehaviour
{
    [System.Serializable]
    public class FileResult
    {
        public bool success;
        public string path;
        public string name;
        public long size;
        public string hash;
        public string errorCode;
        public string errorMessage;
        public long timestamp;
    }

    private Action<FileResult> currentCallback;
    private static FilePicker instance;

    /// <summary>
    /// Get singleton instance
    /// </summary>
    public static FilePicker Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("FilePicker");
                instance = go.AddComponent<FilePicker>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Pick a file from device storage
    /// </summary>
    /// <param name="mimeType">MIME type filter (e.g., "image/*", "video/*", "*/*")</param>
    /// <param name="callback">Callback with file result</param>
    public void PickFile(string mimeType = "*/*", Action<FileResult> callback = null)
    {
        currentCallback = callback;
        
        #if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaClass secureFilePicker = new AndroidJavaClass("com.elipse.filepicker.plugin.SecureFilePicker");
                AndroidJavaObject instance = secureFilePicker.CallStatic<AndroidJavaObject>("getInstance");
                instance.Call("pickFile", gameObject.name, "OnFilePickerResult", mimeType);
                
                Debug.Log($"[FilePicker] Launching file picker for MIME type: {mimeType}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[FilePicker] Failed to launch file picker: {e.Message}");
                callback?.Invoke(new FileResult 
                { 
                    success = false, 
                    errorCode = "LAUNCH_ERROR", 
                    errorMessage = e.Message 
                });
            }
        #else
            Debug.LogWarning("[FilePicker] File picker only works on Android devices");
            callback?.Invoke(new FileResult 
            { 
                success = false, 
                errorCode = "PLATFORM_NOT_SUPPORTED", 
                errorMessage = "File picker only works on Android devices" 
            });
        #endif
    }

    /// <summary>
    /// Pick image files only
    /// </summary>
    public void PickImage(Action<FileResult> callback = null)
    {
        PickFile("image/*", callback);
    }

    /// <summary>
    /// Pick video files only
    /// </summary>
    public void PickVideo(Action<FileResult> callback = null)
    {
        PickFile("video/*", callback);
    }

    /// <summary>
    /// Pick audio files only
    /// </summary>
    public void PickAudio(Action<FileResult> callback = null)
    {
        PickFile("audio/*", callback);
    }

    /// <summary>
    /// Pick document files (PDF, DOC, etc.)
    /// </summary>
    public void PickDocument(Action<FileResult> callback = null)
    {
        PickFile("application/*", callback);
    }

    /// <summary>
    /// Unity callback method - called from Android plugin
    /// </summary>
    /// <param name="jsonResult">JSON result from Android</param>
    public void OnFilePickerResult(string jsonResult)
    {
        Debug.Log($"[FilePicker] Received result: {jsonResult}");
        
        try
        {
            // Parse the JSON result
            var resultWrapper = JsonUtility.FromJson<ResultWrapper>(jsonResult);
            
            FileResult result = new FileResult();
            
            if (resultWrapper.status == "SUCCESS" && !string.IsNullOrEmpty(resultWrapper.data))
            {
                var fileData = JsonUtility.FromJson<FileData>(resultWrapper.data);
                result.success = true;
                result.path = fileData.path;
                result.name = fileData.name;
                result.size = fileData.size;
                result.hash = fileData.hash;
            }
            else if (resultWrapper.status == "CANCELLED")
            {
                result.success = false;
                result.errorCode = "CANCELLED";
                result.errorMessage = "User cancelled file selection";
            }
            else if (resultWrapper.status == "ERROR")
            {
                var errorData = JsonUtility.FromJson<ErrorData>(resultWrapper.data);
                result.success = false;
                result.errorCode = errorData.errorCode;
                result.errorMessage = errorData.errorMessage;
            }
            
            result.timestamp = resultWrapper.timestamp;
            
            currentCallback?.Invoke(result);
        }
        catch (Exception e)
        {
            Debug.LogError($"[FilePicker] Failed to parse result: {e.Message}");
            currentCallback?.Invoke(new FileResult 
            { 
                success = false, 
                errorCode = "PARSE_ERROR", 
                errorMessage = $"Failed to parse result: {e.Message}" 
            });
        }
        finally
        {
            currentCallback = null;
        }
    }

    /// <summary>
    /// Clean up temporary files
    /// </summary>
    public void Cleanup()
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                AndroidJavaClass secureFilePicker = new AndroidJavaClass("com.elipse.filepicker.plugin.SecureFilePicker");
                AndroidJavaObject instance = secureFilePicker.CallStatic<AndroidJavaObject>("getInstance");
                instance.Call("cleanup");
                
                Debug.Log("[FilePicker] Cleanup completed");
            }
            catch (Exception e)
            {
                Debug.LogError($"[FilePicker] Cleanup failed: {e.Message}");
            }
        #endif
    }

    // Helper classes for JSON parsing
    [System.Serializable]
    private class ResultWrapper
    {
        public string status;
        public string data;
        public long timestamp;
    }

    [System.Serializable]
    private class FileData
    {
        public string path;
        public string name;
        public long size;
        public string hash;
    }

    [System.Serializable]
    private class ErrorData
    {
        public string errorCode;
        public string errorMessage;
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            Cleanup();
        }
    }
}