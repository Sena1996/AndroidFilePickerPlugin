using System;
using UnityEngine;

public class AndroidFilePicker : MonoBehaviour
{
    public static event Action<string> OnFileSelected;
    public static event Action<string> OnError;
    
    private static AndroidFilePicker instance;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public static void PickImage()
    {
        if (Application.platform != RuntimePlatform.Android) return;
        
        EnsureInstance();
        
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass bridge = new AndroidJavaClass("com.elipsetech.elipse.media.MediaServiceBridge"))
        {
            AndroidJavaObject bridgeInstance = bridge.CallStatic<AndroidJavaObject>("getInstance");
            bridgeInstance.Call("pickDocument", instance.gameObject.name, "OnImageResult", "image/*");
        }
#endif
    }
    
    public static void PickFile()
    {
        if (Application.platform != RuntimePlatform.Android) return;
        
        EnsureInstance();
        
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass bridge = new AndroidJavaClass("com.elipsetech.elipse.media.MediaServiceBridge"))
        {
            AndroidJavaObject bridgeInstance = bridge.CallStatic<AndroidJavaObject>("getInstance");
            bridgeInstance.Call("pickDocument", instance.gameObject.name, "OnFileResult", "*/*");
        }
#endif
    }
    
    private static void EnsureInstance()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("AndroidFilePicker");
            instance = go.AddComponent<AndroidFilePicker>();
        }
    }
    
    public void OnImageResult(string result)
    {
        OnFileSelected?.Invoke(result);
    }
    
    public void OnFileResult(string result)
    {
        OnFileSelected?.Invoke(result);
    }
}