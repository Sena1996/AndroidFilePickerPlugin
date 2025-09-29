using UnityEngine;
using ElipseTechnology.Utils;

namespace ElipseTechnology.Examples
{
    /// <summary>
    /// Simple Test Script - Quick functionality verification
    /// Attach to any GameObject and press Space to test
    /// </summary>
    public class SimpleTest : MonoBehaviour
    {
        void Start()
        {
            Debug.Log("🚀 File Picker Simple Test Ready");
            Debug.Log($"Platform: {Application.platform}");
            Debug.Log("Press SPACE to test file picker");
            
            if (Application.platform != RuntimePlatform.Android)
            {
                Debug.LogWarning("⚠️ File picker only works on Android - build to device to test");
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                TestFilePicker();
            }
        }

        [ContextMenu("Test File Picker")]
        public void TestFilePicker()
        {
            Debug.Log("🧪 Testing File Picker...");
            
            FilePicker.Instance.PickFile("*/*", result =>
            {
                if (result.success)
                {
                    Debug.Log("✅ SUCCESS!");
                    Debug.Log($"File: {result.name}");
                    Debug.Log($"Size: {FormatSize(result.size)}");
                    Debug.Log($"Path: {result.path}");
                    Debug.Log($"Hash: {result.hash?.Substring(0, 16)}...");
                }
                else
                {
                    Debug.LogWarning("❌ FAILED!");
                    Debug.LogWarning($"Error: {result.errorCode}");
                    Debug.LogWarning($"Message: {result.errorMessage}");
                }
            });
        }

        string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024f:F1} KB";
            return $"{bytes / (1024f * 1024f):F1} MB";
        }

        void OnDestroy()
        {
            FilePicker.Instance?.Cleanup();
        }
    }
}