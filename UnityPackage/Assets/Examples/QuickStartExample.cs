using UnityEngine;
using ElipseTechnology.Utils;

namespace ElipseTechnology.Examples
{
    /// <summary>
    /// Quick Start Example - Minimal File Picker Usage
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
            
            Debug.Log("QuickStart: Press Space to pick a file");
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
            
            FilePicker.Instance.PickFile(mimeType, (result) =>
            {
                if (result.success)
                {
                    // File picked successfully
                    Debug.Log($"✅ File picked: {result.name}");
                    Debug.Log($"   Size: {result.size} bytes");
                    Debug.Log($"   Path: {result.path}");
                    Debug.Log($"   Hash: {result.hash}");
                    
                    // Handle the picked file
                    OnFilePickedSuccess(result);
                }
                else
                {
                    // Error or cancelled
                    Debug.LogWarning($"❌ File picker failed: {result.errorCode}");
                    Debug.LogWarning($"   Message: {result.errorMessage}");
                    
                    // Handle the error
                    OnFilePickedError(result);
                }
            });
        }

        /// <summary>
        /// Called when file is picked successfully
        /// </summary>
        void OnFilePickedSuccess(ElipseTechnology.Utils.FileResult result)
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
        void OnFilePickedError(ElipseTechnology.Utils.FileResult result)
        {
            switch (result.errorCode)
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
                    Debug.LogError($"Unknown error: {result.errorCode}");
                    break;
            }
        }

        /// <summary>
        /// Example: Quick pick different file types
        /// </summary>
        [ContextMenu("Pick Image")]
        public void PickImage() => FilePicker.Instance.PickImage(result => Debug.Log($"Image: {result.name}"));
        
        [ContextMenu("Pick Video")]
        public void PickVideo() => FilePicker.Instance.PickVideo(result => Debug.Log($"Video: {result.name}"));
        
        [ContextMenu("Pick Audio")]
        public void PickAudio() => FilePicker.Instance.PickAudio(result => Debug.Log($"Audio: {result.name}"));
        
        [ContextMenu("Pick Document")]
        public void PickDocument() => FilePicker.Instance.PickDocument(result => Debug.Log($"Document: {result.name}"));
        
        [ContextMenu("Pick PDF")]
        public void PickPDF() => FilePicker.Instance.PickPDF(result => Debug.Log($"PDF: {result.name}"));

        /// <summary>
        /// Cleanup temporary files when done
        /// </summary>
        void OnDestroy()
        {
            // Always cleanup when destroying the component
            FilePicker.Instance?.Cleanup();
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