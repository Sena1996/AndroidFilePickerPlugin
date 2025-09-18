using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Demo script showing how to use the FilePicker
/// Attach this to a GameObject and assign UI elements
/// </summary>
public class FilePickerDemo : MonoBehaviour
{
    [Header("UI References")]
    public Button pickAnyFileButton;
    public Button pickImageButton;
    public Button pickVideoButton;
    public Button pickAudioButton;
    public Button pickDocumentButton;
    public Button cleanupButton;
    public Text statusText;
    public Text resultText;
    public ScrollRect resultScrollRect;

    [Header("Settings")]
    public bool autoCleanupOnExit = true;
    public float statusDisplayTime = 3f;

    private FilePicker filePicker;
    private Coroutine statusCoroutine;

    void Start()
    {
        // Get FilePicker instance
        filePicker = FilePicker.Instance;
        
        // Setup UI
        SetupButtons();
        UpdateStatusText("FilePicker Demo Ready", Color.green);
        
        if (resultText != null)
            resultText.text = "No file selected yet...";
    }

    void SetupButtons()
    {
        // Setup button listeners
        if (pickAnyFileButton != null)
            pickAnyFileButton.onClick.AddListener(() => PickFile("*/*", "any file"));

        if (pickImageButton != null)
            pickImageButton.onClick.AddListener(() => PickFile("image/*", "image"));

        if (pickVideoButton != null)
            pickVideoButton.onClick.AddListener(() => PickFile("video/*", "video"));

        if (pickAudioButton != null)
            pickAudioButton.onClick.AddListener(() => PickFile("audio/*", "audio"));

        if (pickDocumentButton != null)
            pickDocumentButton.onClick.AddListener(() => PickFile("application/*", "document"));

        if (cleanupButton != null)
            cleanupButton.onClick.AddListener(CleanupFiles);
    }

    void PickFile(string mimeType, string fileType)
    {
        UpdateStatusText($"Opening {fileType} picker...", Color.yellow);
        
        filePicker.PickFile(mimeType, (result) => {
            if (result.success)
            {
                ShowSuccessResult(result);
            }
            else
            {
                ShowErrorResult(result);
            }
        });
    }

    void ShowSuccessResult(FilePicker.FileResult result)
    {
        UpdateStatusText("File selected successfully!", Color.green);
        
        string resultInfo = $"✅ FILE SELECTED SUCCESSFULLY\n\n" +
                           $"📁 Name: {result.name}\n" +
                           $"📏 Size: {FormatFileSize(result.size)}\n" +
                           $"📍 Path: {result.path}\n" +
                           $"🔒 Hash: {result.hash}\n" +
                           $"⏰ Time: {System.DateTimeOffset.FromUnixTimeMilliseconds(result.timestamp):yyyy-MM-dd HH:mm:ss}";

        if (resultText != null)
        {
            resultText.text = resultInfo;
            
            // Scroll to top of result
            if (resultScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                resultScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        Debug.Log($"[FilePickerDemo] File selected: {result.name} ({FormatFileSize(result.size)})");
    }

    void ShowErrorResult(FilePicker.FileResult result)
    {
        string errorMessage = result.errorCode switch
        {
            "CANCELLED" => "File selection cancelled by user",
            "PERMISSION_DENIED" => "Permission denied - please grant file access permission",
            "VALIDATION_FAILED" => "File validation failed - file may be corrupted or unsupported",
            "PLATFORM_NOT_SUPPORTED" => "File picker not supported on this platform",
            _ => $"Error: {result.errorMessage}"
        };

        UpdateStatusText(errorMessage, Color.red);

        string resultInfo = $"❌ FILE SELECTION FAILED\n\n" +
                           $"🚨 Error Code: {result.errorCode}\n" +
                           $"💬 Message: {result.errorMessage}\n" +
                           $"⏰ Time: {System.DateTimeOffset.FromUnixTimeMilliseconds(result.timestamp):yyyy-MM-dd HH:mm:ss}";

        if (resultText != null)
            resultText.text = resultInfo;

        Debug.LogWarning($"[FilePickerDemo] File picker error: {result.errorCode} - {result.errorMessage}");
    }

    void CleanupFiles()
    {
        UpdateStatusText("Cleaning up temporary files...", Color.yellow);
        
        filePicker.Cleanup();
        
        if (resultText != null)
            resultText.text = "🧹 Temporary files cleaned up!";
            
        UpdateStatusText("Cleanup completed", Color.green);
    }

    void UpdateStatusText(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;
        }

        // Auto-hide status after delay
        if (statusCoroutine != null)
            StopCoroutine(statusCoroutine);
            
        statusCoroutine = StartCoroutine(HideStatusAfterDelay());
    }

    IEnumerator HideStatusAfterDelay()
    {
        yield return new WaitForSeconds(statusDisplayTime);
        
        if (statusText != null)
        {
            statusText.text = "Ready";
            statusText.color = Color.white;
        }
    }

    string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        double size = bytes;
        int order = 0;
        
        while (size >= 1024 && order < sizes.Length - 1)
        {
            order++;
            size = size / 1024;
        }
        
        return $"{size:0.##} {sizes[order]}";
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus && autoCleanupOnExit)
        {
            // Clean up when app resumes (user might have picked a file)
            filePicker.Cleanup();
        }
    }

    void OnDestroy()
    {
        if (autoCleanupOnExit)
        {
            filePicker?.Cleanup();
        }
    }

    // Quick test methods for debugging
    [ContextMenu("Test Pick Any File")]
    void TestPickAnyFile()
    {
        PickFile("*/*", "any file");
    }

    [ContextMenu("Test Pick Image")]
    void TestPickImage()
    {
        PickFile("image/*", "image");
    }

    [ContextMenu("Test Cleanup")]
    void TestCleanup()
    {
        CleanupFiles();
    }
}