using UnityEngine;

/// <summary>
/// Quick start example - minimal code to test file picker
/// Attach this to any GameObject and it will work immediately
/// </summary>
public class QuickStartExample : MonoBehaviour
{
    [Header("Quick Test")]
    public KeyCode testKey = KeyCode.Space;
    
    void Start()
    {
        Debug.Log("[QuickStart] File Picker ready! Press SPACE to test or call PickAnyFile()");
    }

    void Update()
    {
        // Test with spacebar
        if (Input.GetKeyDown(testKey))
        {
            PickAnyFile();
        }
    }

    /// <summary>
    /// Pick any file type - simplest usage
    /// </summary>
    public void PickAnyFile()
    {
        FilePicker.Instance.PickFile("*/*", (result) =>
        {
            if (result.success)
            {
                Debug.Log($"✅ File picked: {result.name} ({result.size} bytes)");
                // Your code here - use result.path to access the file
            }
            else
            {
                Debug.LogWarning($"❌ File picker failed: {result.errorCode}");
            }
        });
    }

    /// <summary>
    /// Pick image only
    /// </summary>
    public void PickImage()
    {
        FilePicker.Instance.PickImage((result) =>
        {
            if (result.success)
            {
                Debug.Log($"🖼️ Image picked: {result.name}");
                // Load image from result.path
            }
        });
    }

    /// <summary>
    /// Pick video only
    /// </summary>
    public void PickVideo()
    {
        FilePicker.Instance.PickVideo((result) =>
        {
            if (result.success)
            {
                Debug.Log($"🎥 Video picked: {result.name}");
                // Load video from result.path
            }
        });
    }
}