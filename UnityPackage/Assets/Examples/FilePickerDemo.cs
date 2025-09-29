using UnityEngine;
using UnityEngine.UI;
using ElipseTechnology.Utils;

namespace ElipseTechnology.Demo
{
    /// <summary>
    /// Complete File Picker Demo with UI
    /// Attach this script to a GameObject with Canvas
    /// </summary>
    public class FilePickerDemo : MonoBehaviour
    {
        [Header("UI References")]
        public Button pickAnyFileButton;
        public Button pickImageButton;
        public Button pickVideoButton;
        public Button pickAudioButton;
        public Button pickDocumentButton;
        public Button pickPDFButton;
        public Button cleanupButton;
        
        [Header("Result Display")]
        public Text resultText;
        public Text statusText;

        void Start()
        {
            SetupUI();
        }

        void SetupUI()
        {
            // Create UI if not assigned
            if (pickAnyFileButton == null)
            {
                CreateDemoUI();
            }

            // Setup button listeners
            pickAnyFileButton?.onClick.AddListener(() => PickFile("*/*", "Any File"));
            pickImageButton?.onClick.AddListener(() => FilePicker.Instance.PickImage(OnFileResult));
            pickVideoButton?.onClick.AddListener(() => FilePicker.Instance.PickVideo(OnFileResult));
            pickAudioButton?.onClick.AddListener(() => FilePicker.Instance.PickAudio(OnFileResult));
            pickDocumentButton?.onClick.AddListener(() => FilePicker.Instance.PickDocument(OnFileResult));
            pickPDFButton?.onClick.AddListener(() => FilePicker.Instance.PickPDF(OnFileResult));
            cleanupButton?.onClick.AddListener(() => {
                FilePicker.Instance.Cleanup();
                ShowStatus("Cleanup completed");
            });

            ShowStatus("File Picker Demo Ready");
        }

        void PickFile(string mimeType, string description)
        {
            ShowStatus($"Picking {description}...");
            FilePicker.Instance.PickFile(mimeType, OnFileResult);
        }

        void OnFileResult(ElipseTechnology.Utils.FileResult result)
        {
            if (result.success)
            {
                string resultInfo = $"✅ SUCCESS\n" +
                                  $"📁 Name: {result.name}\n" +
                                  $"📏 Size: {FormatFileSize(result.size)}\n" +
                                  $"📍 Path: {result.path}\n" +
                                  $"🔐 Hash: {result.hash?.Substring(0, 16)}...\n" +
                                  $"⏰ Time: {FormatTimestamp(result.timestamp)}";
                
                ShowResult(resultInfo);
                ShowStatus($"File picked: {result.name}");
                
                Debug.Log($"File picked successfully: {result.name} ({FormatFileSize(result.size)})");
            }
            else
            {
                string errorInfo = $"❌ ERROR\n" +
                                 $"Code: {result.errorCode}\n" +
                                 $"Message: {result.errorMessage}";
                
                ShowResult(errorInfo);
                ShowStatus($"Error: {result.errorCode}");
                
                Debug.LogWarning($"File picker error: {result.errorCode} - {result.errorMessage}");
            }
        }

        void ShowResult(string text)
        {
            if (resultText != null)
                resultText.text = text;
            else
                Debug.Log($"Result: {text}");
        }

        void ShowStatus(string text)
        {
            if (statusText != null)
                statusText.text = text;
            else
                Debug.Log($"Status: {text}");
        }

        string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024f:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024f * 1024f):F1} MB";
            return $"{bytes / (1024f * 1024f * 1024f):F1} GB";
        }

        string FormatTimestamp(long timestamp)
        {
            var dateTime = new System.DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(timestamp);
            return dateTime.ToLocalTime().ToString("HH:mm:ss");
        }

        /// <summary>
        /// Creates a simple demo UI programmatically
        /// </summary>
        void CreateDemoUI()
        {
            // This is a basic example - in practice, create UI through Unity Editor
            Debug.Log("Create UI elements through Unity Editor and assign to public fields");
            Debug.Log("Or use this script as reference for your own UI implementation");
        }

        void OnDestroy()
        {
            // Cleanup when demo is destroyed
            FilePicker.Instance?.Cleanup();
        }
    }
}