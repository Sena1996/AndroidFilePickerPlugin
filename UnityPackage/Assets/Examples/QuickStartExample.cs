using UnityEngine;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Examples
{
    /// <summary>
    /// Quick Start Example - Minimal MediaService Usage
    /// Demonstrates UnityServiceBridge MediaService
    /// Attach this script to any GameObject
    /// </summary>
    public class QuickStartExample : MonoBehaviour
    {
        [Header("Settings")]
        [Tooltip("MIME type filter for file picker")]
        public string mimeType = "*/*";
        
        [Tooltip("Auto-pick file on Start")]
        public bool pickOnStart = false;

        void Start()
        {
            if (pickOnStart)
            {
                PickFile();
            }
            
            Debug.Log("QuickStart: Press Space to pick a file using MediaService");
        }

        void Update()
        {
            // Press Space to pick file
            if (Input.GetKeyDown(KeyCode.Space))
            {
                PickFile();
            }
        }

        /// <summary>
        /// Pick a file using the specified MIME type
        /// </summary>
        public void PickFile()
        {
            Debug.Log($"Picking file with MIME type: {mimeType}");
            
            var request = new DocumentRequest { MimeTypes = new[] { mimeType } };
            ServiceBridge.Services.Media.PickDocument(request, (result) =>
            {
                if (result.Success)
                {
                    // File picked successfully
                    Debug.Log($"✅ File picked: {result.Name}");
                    Debug.Log($"   Size: {result.Size} bytes");
                    Debug.Log($"   Path: {result.Path}");
                    Debug.Log($"   Hash: {result.Hash}");
                    
                    // Handle the picked file
                    OnFilePickedSuccess(result);
                }
                else
                {
                    // Error or cancelled
                    Debug.LogWarning($"❌ MediaService failed: {result.ErrorCode}");
                    Debug.LogWarning($"   Message: {result.ErrorMessage}");
                    
                    // Handle the error
                    OnFilePickedError(result);
                }
            });
        }

        /// <summary>
        /// Called when file is picked successfully
        /// </summary>
        void OnFilePickedSuccess(MediaResult result)
        {
            // Add your file handling logic here
            // Example: Load image, read text file, etc.
            
            Debug.Log("File is ready to use!");
            
            // Example: Read file as bytes
            // byte[] fileBytes = System.IO.File.ReadAllBytes(result.path);
            
            // Example: Load image texture
            // if (result.name.ToLower().EndsWith(".jpg") || result.name.ToLower().EndsWith(".png"))
            // {
            //     StartCoroutine(LoadImageFromFile(result.path));
            // }
        }

        /// <summary>
        /// Called when file picker fails or is cancelled
        /// </summary>
        void OnFilePickedError(MediaResult result)
        {
            switch (result.ErrorCode)
            {
                case "CANCELLED":
                    Debug.Log("User cancelled file selection");
                    break;
                    
                case "PERMISSION_DENIED":
                    Debug.LogWarning("Permission denied. Please grant file access in settings.");
                    break;
                    
                case "VALIDATION_FAILED":
                    Debug.LogWarning("File validation failed. File may be corrupted or unsafe.");
                    break;
                    
                case "PLATFORM_NOT_SUPPORTED":
                    Debug.LogWarning("File picker only works on Android devices.");
                    break;
                    
                default:
                    Debug.LogError($"Unknown error: {result.ErrorCode}");
                    break;
            }
        }

        /// <summary>
        /// Example: Quick pick different file types
        /// </summary>
        [ContextMenu("Pick Image")]
        public void PickImage() => ServiceBridge.Services.Media.PickDocument(
            new DocumentRequest { MimeTypes = new[] { "image/*" } }, 
            result => Debug.Log($"Image: {result.Name}"));
        
        [ContextMenu("Pick Video")]
        public void PickVideo() => ServiceBridge.Services.Media.PickDocument(
            new DocumentRequest { MimeTypes = new[] { "video/*" } }, 
            result => Debug.Log($"Video: {result.Name}"));
        
        [ContextMenu("Pick Audio")]
        public void PickAudio() => ServiceBridge.Services.Media.PickDocument(
            new DocumentRequest { MimeTypes = new[] { "audio/*" } }, 
            result => Debug.Log($"Audio: {result.Name}"));
        
        [ContextMenu("Pick Document")]
        public void PickDocument() => ServiceBridge.Services.Media.PickDocument(
            new DocumentRequest { MimeTypes = new[] { "application/*", "text/*" } }, 
            result => Debug.Log($"Document: {result.Name}"));
        
        [ContextMenu("Pick PDF")]
        public void PickPDF() => ServiceBridge.Services.Media.PickDocument(
            new DocumentRequest { MimeTypes = new[] { "application/pdf" } }, 
            result => Debug.Log($"PDF: {result.Name}"));

        [ContextMenu("Pick Multiple Images")]
        public void PickMultipleImages() => ServiceBridge.Services.Media.PickMultipleDocuments(
            new MultiDocumentRequest { MimeTypes = new[] { "image/*" }, MaxFiles = 5, AllowMixedTypes = false }, 
            results => Debug.Log($"Selected {results.Length} images"));

        [ContextMenu("Pick Multiple Files")]
        public void PickMultipleFiles() => ServiceBridge.Services.Media.PickMultipleDocuments(
            new MultiDocumentRequest { MimeTypes = new[] { "*/*" }, MaxFiles = 10, AllowMixedTypes = true }, 
            results => {
                Debug.Log($"Selected {results.Length} files:");
                foreach (var result in results)
                {
                    if (result.Success)
                        Debug.Log($"  ✅ {result.Name} ({result.Size} bytes)");
                    else
                        Debug.Log($"  ❌ Error: {result.ErrorCode}");
                }
            });

        [ContextMenu("Pick Image with Metadata")]
        public void PickImageWithMetadata()
        {
            var request = new DocumentRequest 
            { 
                MimeTypes = new[] { "image/*" },
                GenerateThumbnails = true,
                ExtractMetadata = true,
                ThumbnailSize = ThumbnailSize.Large
            };
            
            ServiceBridge.Services.Media.PickDocument(request, (result) =>
            {
                if (result.Success)
                {
                    Debug.Log($"✅ Image picked: {result.Name}");
                    Debug.Log($"   Size: {result.Size} bytes");
                    if (!string.IsNullOrEmpty(result.ThumbnailPath))
                        Debug.Log($"   Thumbnail: {result.ThumbnailPath}");
                    if (result.Metadata != null)
                    {
                        Debug.Log($"   Dimensions: {result.Metadata.Width}x{result.Metadata.Height}");
                        Debug.Log($"   Camera: {result.Metadata.CameraModel}");
                        Debug.Log($"   Date: {result.Metadata.DateTaken}");
                    }
                }
                else
                {
                    Debug.LogError($"❌ Error: {result.ErrorCode}");
                }
            }, (progress) =>
            {
                Debug.Log($"Progress: {progress.CurrentOperation} - {progress.Progress:P}");
            });
        }

        [ContextMenu("Pick Video with Thumbnail")]
        public void PickVideoWithThumbnail()
        {
            var request = new DocumentRequest 
            { 
                MimeTypes = new[] { "video/*" },
                GenerateThumbnails = true,
                ExtractMetadata = true,
                ThumbnailSize = ThumbnailSize.Medium
            };
            
            ServiceBridge.Services.Media.PickDocument(request, (result) =>
            {
                if (result.Success)
                {
                    Debug.Log($"✅ Video picked: {result.Name}");
                    if (!string.IsNullOrEmpty(result.ThumbnailPath))
                        Debug.Log($"   Thumbnail generated: {result.ThumbnailPath}");
                    if (result.Metadata != null)
                    {
                        Debug.Log($"   Duration: {result.Metadata.Duration}");
                        Debug.Log($"   Resolution: {result.Metadata.Width}x{result.Metadata.Height}");
                    }
                }
            });
        }

        /// <summary>
        /// Example: Camera operations
        /// </summary>
        [ContextMenu("Capture Photo")]
        public void CapturePhoto() => ServiceBridge.Services.Media.CapturePhoto(
            new PhotoCaptureRequest { Quality = PhotoQuality.High, CameraFacing = CameraFacing.Back }, 
            result => Debug.Log($"Photo: {result.Name}"));
        
        [ContextMenu("Capture Video")]
        public void CaptureVideo() => ServiceBridge.Services.Media.CaptureVideo(
            new VideoCaptureRequest { Quality = VideoQuality.HD, MaxDurationSeconds = 30 }, 
            result => Debug.Log($"Video: {result.Name}"));

        /// <summary>
        /// Cleanup temporary files when done
        /// </summary>
        void OnDestroy()
        {
            // Always cleanup when destroying the component
            ServiceBridge.Services.Media?.Cleanup();
        }

        /// <summary>
        /// Example coroutine to load image from file path
        /// </summary>
        /*
        System.Collections.IEnumerator LoadImageFromFile(string path)
        {
            byte[] fileData = System.IO.File.ReadAllBytes(path);
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(fileData);
            
            // Use the texture...
            // GetComponent<Renderer>().material.mainTexture = texture;
            
            yield return null;
        }
        */
    }
}