using UnityEngine;
using UnityEngine.UI;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Examples
{
    /// <summary>
    /// Complete MediaService Demo with UI
    /// Demonstrates UnityServiceBridge MediaService functionality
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
        public Button pickMultipleImagesButton;
        public Button pickMultipleFilesButton;
        public Button capturePhotoButton;
        public Button captureVideoButton;
        public Button cleanupButton;
        
        [Header("Result Display")]
        public Text resultText;
        public Text statusText;
        public Slider progressSlider;
        public Text progressText;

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
            pickImageButton?.onClick.AddListener(() => PickDocument(new DocumentRequest { MimeTypes = new[] { "image/*" } }, "Image"));
            pickVideoButton?.onClick.AddListener(() => PickDocument(new DocumentRequest { MimeTypes = new[] { "video/*" } }, "Video"));
            pickAudioButton?.onClick.AddListener(() => PickDocument(new DocumentRequest { MimeTypes = new[] { "audio/*" } }, "Audio"));
            pickDocumentButton?.onClick.AddListener(() => PickDocument(new DocumentRequest { MimeTypes = new[] { "application/*", "text/*" } }, "Document"));
            pickPDFButton?.onClick.AddListener(() => PickDocument(new DocumentRequest { MimeTypes = new[] { "application/pdf" } }, "PDF"));
            pickMultipleImagesButton?.onClick.AddListener(() => PickMultipleDocuments(new MultiDocumentRequest { MimeTypes = new[] { "image/*" }, MaxFiles = 5 }, "Multiple Images"));
            pickMultipleFilesButton?.onClick.AddListener(() => PickMultipleDocuments(new MultiDocumentRequest { MimeTypes = new[] { "*/*" }, MaxFiles = 10, AllowMixedTypes = true }, "Multiple Files"));
            capturePhotoButton?.onClick.AddListener(() => CapturePhoto());
            captureVideoButton?.onClick.AddListener(() => CaptureVideo());
            cleanupButton?.onClick.AddListener(() => {
                ServiceBridge.Services.Media.Cleanup();
                ShowStatus("Cleanup completed");
            });

            ShowStatus("MediaService Demo Ready");
        }

        void PickFile(string mimeType, string description)
        {
            ShowStatus($"Picking {description}...");
            var request = new DocumentRequest { MimeTypes = new[] { mimeType } };
            ServiceBridge.Services.Media.PickDocument(request, OnFileResult);
        }

        void PickDocument(DocumentRequest request, string description)
        {
            ShowStatus($"Picking {description}...");
            ShowProgress(0f, "Initializing...");
            ServiceBridge.Services.Media.PickDocument(request, OnFileResult, OnProgressUpdate);
        }

        void PickMultipleDocuments(MultiDocumentRequest request, string description)
        {
            ShowStatus($"Picking {description}...");
            ServiceBridge.Services.Media.PickMultipleDocuments(request, OnMultipleFileResult);
        }

        void CapturePhoto()
        {
            ShowStatus("Capturing photo...");
            var request = new PhotoCaptureRequest
            {
                Quality = PhotoQuality.High,
                CameraFacing = CameraFacing.Back,
                SaveToGallery = false
            };
            ServiceBridge.Services.Media.CapturePhoto(request, OnFileResult);
        }

        void CaptureVideo()
        {
            ShowStatus("Capturing video...");
            var request = new VideoCaptureRequest
            {
                Quality = VideoQuality.HD,
                MaxDurationSeconds = 60,
                CameraFacing = CameraFacing.Back,
                SaveToGallery = false
            };
            ServiceBridge.Services.Media.CaptureVideo(request, OnFileResult);
        }

        void OnFileResult(MediaResult result)
        {
            HideProgress();
            
            if (result.Success)
            {
                string resultInfo = $"✅ SUCCESS\n" +
                                  $"📁 Name: {result.Name}\n" +
                                  $"📏 Size: {FormatFileSize(result.Size)}\n" +
                                  $"📍 Path: {result.Path}\n" +
                                  $"🔐 Hash: {result.Hash?.Substring(0, 16)}...\n" +
                                  $"⏰ Time: {result.Timestamp.ToString("HH:mm:ss")}";

                // Add thumbnail info if available
                if (!string.IsNullOrEmpty(result.ThumbnailPath))
                    resultInfo += $"\n🖼️ Thumbnail: Available";

                // Add metadata info if available
                if (result.Metadata != null)
                {
                    if (result.Metadata.Width > 0 && result.Metadata.Height > 0)
                        resultInfo += $"\n📐 Dimensions: {result.Metadata.Width}x{result.Metadata.Height}";
                    if (!string.IsNullOrEmpty(result.Metadata.CameraModel))
                        resultInfo += $"\n📷 Camera: {result.Metadata.CameraModel}";
                    if (result.Metadata.Duration.TotalSeconds > 0)
                        resultInfo += $"\n⏱️ Duration: {result.Metadata.Duration:mm\\:ss}";
                }
                
                ShowResult(resultInfo);
                ShowStatus($"File picked: {result.Name}");
                
                Debug.Log($"File picked successfully: {result.Name} ({FormatFileSize(result.Size)})");
            }
            else
            {
                string errorInfo = $"❌ ERROR\n" +
                                 $"Code: {result.ErrorCode}\n" +
                                 $"Message: {result.ErrorMessage}";
                
                ShowResult(errorInfo);
                ShowStatus($"Error: {result.ErrorCode}");
                
                Debug.LogWarning($"MediaService error: {result.ErrorCode} - {result.ErrorMessage}");
            }
        }

        void OnMultipleFileResult(MediaResult[] results)
        {
            HideProgress();
            
            if (results != null && results.Length > 0 && results[0].Success)
            {
                string resultInfo = $"✅ MULTIPLE FILES SUCCESS\n" +
                                  $"📁 Count: {results.Length} files\n";
                
                long totalSize = 0;
                foreach (var result in results)
                {
                    if (result.Success)
                    {
                        totalSize += result.Size;
                        resultInfo += $"  • {result.Name} ({FormatFileSize(result.Size)})\n";
                        if (!string.IsNullOrEmpty(result.ThumbnailPath))
                            resultInfo += $"    🖼️ Thumbnail available\n";
                    }
                }
                
                resultInfo += $"📏 Total Size: {FormatFileSize(totalSize)}";
                
                ShowResult(resultInfo);
                ShowStatus($"Multiple files picked: {results.Length} files");
                
                Debug.Log($"Multiple files picked successfully: {results.Length} files, total size: {FormatFileSize(totalSize)}");
            }
            else
            {
                var errorResult = results?[0] ?? new MediaResult { ErrorCode = "UNKNOWN", ErrorMessage = "Unknown error" };
                string errorInfo = $"❌ MULTIPLE FILES ERROR\n" +
                                 $"Code: {errorResult.ErrorCode}\n" +
                                 $"Message: {errorResult.ErrorMessage}";
                
                ShowResult(errorInfo);
                ShowStatus($"Error: {errorResult.ErrorCode}");
                
                Debug.LogWarning($"MediaService multiple files error: {errorResult.ErrorCode} - {errorResult.ErrorMessage}");
            }
        }

        void OnProgressUpdate(MediaProgress progress)
        {
            ShowProgress(progress.Progress, $"{progress.CurrentOperation} - {progress.CurrentFileName}");
            Debug.Log($"Progress: {progress.CurrentOperation} ({progress.Progress:P})");
        }

        void ShowProgress(float progress, string operation)
        {
            if (progressSlider != null)
            {
                progressSlider.gameObject.SetActive(true);
                progressSlider.value = progress;
            }
            
            if (progressText != null)
            {
                progressText.gameObject.SetActive(true);
                progressText.text = $"{operation} - {progress:P}";
            }
        }

        void HideProgress()
        {
            if (progressSlider != null)
                progressSlider.gameObject.SetActive(false);
            
            if (progressText != null)
                progressText.gameObject.SetActive(false);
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
            ServiceBridge.Services.Media?.Cleanup();
        }
    }
}