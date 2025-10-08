using System;
using UnityEngine;

/// <summary>
/// Simple Android File Picker for Unity
/// Drop this script on any GameObject and call the static methods
/// </summary>
public class AndroidFilePicker : MonoBehaviour
{
    private static AndroidFilePicker _instance;
    
    // Events for callbacks
    public static event Action<FileResult> OnFileSelected;
    public static event Action<AuthResult> OnGoogleAuth;
    
    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    #region File Picker Methods
    
    /// <summary>
    /// Pick any file from device
    /// </summary>
    public static void PickFile()
    {
        PickFileWithType("*/*");
    }
    
    /// <summary>
    /// Pick image from device
    /// </summary>
    public static void PickImage()
    {
        PickFileWithType("image/*");
    }
    
    /// <summary>
    /// Pick video from device
    /// </summary>
    public static void PickVideo()
    {
        PickFileWithType("video/*");
    }
    
    /// <summary>
    /// Pick audio from device
    /// </summary>
    public static void PickAudio()
    {
        PickFileWithType("audio/*");
    }
    
    /// <summary>
    /// Pick document from device
    /// </summary>
    public static void PickDocument()
    {
        PickFileWithType("application/*");
    }
    
    /// <summary>
    /// Pick file with specific MIME type
    /// </summary>
    public static void PickFileWithType(string mimeType)
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("File picker only works on Android devices");
            return;
        }
        
        EnsureInstance();
        
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass bridgeClass = new AndroidJavaClass("com.elipsetech.elipse.media.MediaServiceBridge"))
        {
            AndroidJavaObject bridge = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
            bridge.Call("pickDocument", _instance.gameObject.name, "OnFilePickerResult", mimeType);
        }
#else
        Debug.Log($"File picker called with type: {mimeType} (Android build required)");
#endif
    }
    
    #endregion
    
    #region Google Authentication Methods
    
    /// <summary>
    /// Sign in with Google
    /// </summary>
    public static void SignInWithGoogle(string clientId)
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("Google auth only works on Android devices");
            return;
        }
        
        EnsureInstance();
        
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass bridgeClass = new AndroidJavaClass("com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced"))
        {
            AndroidJavaObject bridge = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
            bridge.Call("signInWithGoogle", _instance.gameObject.name, true, true, true, clientId);
        }
#else
        Debug.Log($"Google sign in called with client ID: {clientId} (Android build required)");
#endif
    }
    
    /// <summary>
    /// Sign out from Google
    /// </summary>
    public static void SignOutGoogle()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("Google auth only works on Android devices");
            return;
        }
        
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass bridgeClass = new AndroidJavaClass("com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced"))
        {
            AndroidJavaObject bridge = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
            bridge.Call("signOut");
        }
#else
        Debug.Log("Google sign out called (Android build required)");
#endif
    }
    
    #endregion
    
    #region Unity Callbacks (Called from Android)
    
    /// <summary>
    /// Called by Android when file is selected
    /// </summary>
    public void OnFilePickerResult(string jsonResult)
    {
        try
        {
            var result = JsonUtility.FromJson<FileResult>(jsonResult);
            OnFileSelected?.Invoke(result);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to parse file picker result: {e.Message}");
        }
    }
    
    /// <summary>
    /// Called by Android when Google auth completes
    /// </summary>
    public void OnGoogleAuthResult(string jsonResult)
    {
        try
        {
            var result = JsonUtility.FromJson<AuthResult>(jsonResult);
            OnGoogleAuth?.Invoke(result);
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to parse Google auth result: {e.Message}");
        }
    }
    
    #endregion
    
    #region Helper Methods
    
    private static void EnsureInstance()
    {
        if (_instance == null)
        {
            GameObject go = new GameObject("AndroidFilePicker");
            _instance = go.AddComponent<AndroidFilePicker>();
        }
    }
    
    #endregion
}

#region Data Classes

[Serializable]
public class FileResult
{
    public bool success;
    public string status;
    public string data;
    public string path;
    public string name;
    public long size;
    public string hash;
    public string errorCode;
    public string errorMessage;
    public long timestamp;
}

[Serializable]
public class AuthResult
{
    public bool success;
    public string status;
    public string email;
    public string name;
    public string idToken;
    public string accessToken;
    public string errorCode;
    public string errorMessage;
}

#endregion