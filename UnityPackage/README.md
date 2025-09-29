# Elipse Technology - File Picker Unity Package

A secure, enterprise-grade file picker plugin for Unity Android applications.

**Package:** `com.elipseTechnology.sena.devApp.template.utils`  
**Unity Version:** 2020.3 or higher  
**Android API:** 23+ (Android 6.0+)

## 🚀 Quick Installation

### Method 1: Drag & Drop (Recommended)
1. **Download** this UnityPackage folder
2. **Drag** the entire `Assets/` folder into your Unity project's `Assets/` folder
3. **Done!** Unity will automatically organize all files correctly

### Method 2: Manual Installation
1. Copy files maintaining the folder structure:
   ```
   YourUnityProject/Assets/
   ├── Plugins/Android/
   │   ├── AndroidFilePickerPlugin.aar
   │   └── AndroidManifest.xml
   ├── Scripts/ElipseTechnology/
   │   └── FilePicker.cs
   └── Examples/ (optional)
       ├── QuickStartExample.cs
       └── FilePickerDemo.cs
   ```

### Method 3: Unity Package Manager (UPM)
1. In Unity: `Window → Package Manager → Add package from disk`
2. Select the `package.json` file in this folder
3. Unity will import the package automatically

## 📱 Unity Project Setup

### 1. Configure Player Settings
**File → Build Settings → Player Settings → Android Settings:**

```
✅ Package Name: com.elipseTechnology.sena.devApp.template.utils (or your own)
✅ Minimum API Level: 23 (Android 6.0)
✅ Target API Level: Automatic (highest installed)
✅ Scripting Backend: IL2CPP
✅ API Compatibility: .NET Standard 2.1
```

### 2. Quick Test
Create a test script and attach it to any GameObject:

```csharp
using UnityEngine;
using ElipseTechnology.Utils;

public class TestFilePicker : MonoBehaviour
{
    void Start()
    {
        // Test file picker on Android device
        if (Application.platform == RuntimePlatform.Android)
        {
            FilePicker.Instance.PickImage(result => {
                if (result.success) {
                    Debug.Log($"✅ Image picked: {result.name} ({result.size} bytes)");
                } else {
                    Debug.Log($"❌ Error: {result.errorCode}");
                }
            });
        }
    }
}
```

### 3. Build and Test
1. **Build Settings:** Switch to Android platform
2. **Build and Run** on Android device (not emulator)
3. **Grant permissions** when prompted
4. **Test file selection**

## 📖 Usage Guide

### Basic Usage

```csharp
using ElipseTechnology.Utils;

public class MyScript : MonoBehaviour 
{
    void PickFiles() 
    {
        // Pick any file
        FilePicker.Instance.PickFile("*/*", OnFileResult);
        
        // Pick specific file types
        FilePicker.Instance.PickImage(OnFileResult);
        FilePicker.Instance.PickVideo(OnFileResult);
        FilePicker.Instance.PickAudio(OnFileResult);
        FilePicker.Instance.PickDocument(OnFileResult);
        FilePicker.Instance.PickPDF(OnFileResult);
    }
    
    void OnFileResult(FileResult result) 
    {
        if (result.success) {
            Debug.Log($"File: {result.name}");
            Debug.Log($"Size: {result.size} bytes");
            Debug.Log($"Path: {result.path}");
            Debug.Log($"Hash: {result.hash}");
            
            // Use the file...
            ProcessFile(result.path);
        } else {
            Debug.LogError($"Error: {result.errorCode} - {result.errorMessage}");
        }
    }
}
```

### File Result Properties

```csharp
public class FileResult 
{
    public bool success;           // true if file selected successfully
    public string path;            // Full path to selected file
    public string name;            // File name with extension
    public long size;              // File size in bytes
    public string hash;            // SHA-256 hash for integrity verification
    public string errorCode;       // Error code if failed
    public string errorMessage;    // Human-readable error message
    public long timestamp;         // Selection timestamp (Unix milliseconds)
}
```

### MIME Type Examples

| File Type | MIME Type | Usage |
|-----------|-----------|--------|
| Any file | `*/*` | `PickFile("*/*", callback)` |
| Images | `image/*` | `PickImage(callback)` |
| Videos | `video/*` | `PickVideo(callback)` |
| Audio | `audio/*` | `PickAudio(callback)` |
| Documents | `application/*` | `PickDocument(callback)` |
| PDF only | `application/pdf` | `PickPDF(callback)` |
| Excel files | `application/vnd.ms-excel` | `PickFile("application/vnd.ms-excel", callback)` |

## 🔒 Security Features

- ✅ **File Validation** - Automatic security checks and malware detection
- ✅ **Size Limits** - Maximum 100MB file size protection
- ✅ **File Type Validation** - MIME type verification and extension blocking
- ✅ **SHA-256 Hashing** - File integrity verification
- ✅ **Private Storage** - Files copied to app's secure directory
- ✅ **Magic Bytes Check** - Binary signature validation to prevent spoofing
- ✅ **Automatic Cleanup** - Temporary files automatically removed

## 📁 Package Structure

```
UnityPackage/Assets/
├── Plugins/Android/                    🤖 Android Integration
│   ├── AndroidFilePickerPlugin.aar    - Compiled Android plugin
│   └── AndroidManifest.xml            - Required permissions
├── Scripts/ElipseTechnology/           📝 Core Scripts
│   └── FilePicker.cs                   - Main Unity API
└── Examples/                           💡 Usage Examples
    ├── QuickStartExample.cs            - Minimal usage example
    └── FilePickerDemo.cs               - Complete UI demo with buttons
```

## 💡 Examples

### 1. QuickStartExample.cs
- **Purpose:** Minimal file picker usage
- **Usage:** Attach to any GameObject, press Space to test
- **Features:** Basic file selection with console logging

### 2. FilePickerDemo.cs  
- **Purpose:** Complete UI demonstration
- **Usage:** Attach to GameObject with Canvas and UI elements
- **Features:** Buttons for different file types, result display, error handling

### 3. Custom Implementation
Create your own scripts using the FilePicker API:

```csharp
using UnityEngine;
using UnityEngine.UI;
using ElipseTechnology.Utils;

public class ImageUploader : MonoBehaviour 
{
    [Header("UI Elements")]
    public Button selectImageButton;
    public RawImage previewImage;
    public Text statusText;
    
    void Start() 
    {
        selectImageButton.onClick.AddListener(SelectImage);
    }
    
    void SelectImage() 
    {
        statusText.text = "Selecting image...";
        
        FilePicker.Instance.PickImage(result => {
            if (result.success) {
                statusText.text = $"Image selected: {result.name}";
                LoadImagePreview(result.path);
            } else {
                statusText.text = $"Failed: {result.errorMessage}";
            }
        });
    }
    
    void LoadImagePreview(string imagePath) 
    {
        // Load and display image
        byte[] imageData = System.IO.File.ReadAllBytes(imagePath);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(imageData);
        previewImage.texture = texture;
    }
}
```

## 🛠️ Error Handling

| Error Code | Description | Solution |
|------------|-------------|----------|
| `CANCELLED` | User cancelled selection | Normal behavior, no action needed |
| `PERMISSION_DENIED` | Missing file access permission | Guide user to grant permissions in settings |
| `VALIDATION_FAILED` | File failed security checks | File may be corrupted or unsafe |
| `PLATFORM_NOT_SUPPORTED` | Running on non-Android platform | Build and test on Android device |
| `LAUNCH_ERROR` | Failed to open file picker | Check plugin installation |
| `PROCESSING_ERROR` | Error during file processing | Check file integrity, try different file |

## 📱 Android Permissions

The plugin automatically handles these permissions:

**Android 13+ (API 33+):**
- `READ_MEDIA_IMAGES` - For image files
- `READ_MEDIA_VIDEO` - For video files  
- `READ_MEDIA_AUDIO` - For audio files

**Android 12 and below (API 32-):**
- `READ_EXTERNAL_STORAGE` - For all file access

**Always Required:**
- `INTERNET` - For cloud upload functionality
- `ACCESS_NETWORK_STATE` - For network status checking

## 🚨 Troubleshooting

### Common Issues

**1. "Platform not supported" error**
- **Cause:** Running in Unity Editor or non-Android platform
- **Solution:** Build and test on actual Android device

**2. Permission denied errors**
- **Cause:** User denied file access permission
- **Solution:** Guide user to Settings → Apps → Your App → Permissions

**3. File picker doesn't open**
- **Cause:** Missing AAR file or incorrect package name
- **Solution:** Ensure `AndroidFilePickerPlugin.aar` is in `Assets/Plugins/Android/`

**4. Build errors**
- **Cause:** Missing dependencies or incorrect Unity settings
- **Solution:** Check minimum API level (23+) and scripting backend (IL2CPP)

### Best Practices

```csharp
public class BestPracticesExample : MonoBehaviour 
{
    void SelectFile() 
    {
        // 1. Always check platform
        if (Application.platform != RuntimePlatform.Android) {
            Debug.LogWarning("File picker only works on Android");
            return;
        }
        
        // 2. Handle all possible results
        FilePicker.Instance.PickFile("*/*", result => {
            if (result.success) {
                // 3. Validate file before use
                if (ValidateFile(result)) {
                    ProcessFile(result);
                }
            } else {
                // 4. Provide user-friendly error messages
                ShowUserError(result.errorCode);
            }
        });
    }
    
    bool ValidateFile(FileResult result) 
    {
        // Check file size
        if (result.size > 50 * 1024 * 1024) { // 50MB limit
            Debug.LogWarning("File too large");
            return false;
        }
        
        // Check file type by extension
        string extension = System.IO.Path.GetExtension(result.name).ToLower();
        if (!IsAllowedExtension(extension)) {
            Debug.LogWarning("File type not allowed");
            return false;
        }
        
        return true;
    }
    
    // 5. Always cleanup when done
    void OnDestroy() 
    {
        FilePicker.Instance?.Cleanup();
    }
}
```

## 📞 Support

- **Package Version:** 1.0.0
- **Unity Version:** 2020.3+
- **Android Version:** 6.0+ (API 23+)
- **Issues:** Check Unity Console for detailed error logs
- **Updates:** Check for newer AAR files in the Android project

## 🎉 You're Ready!

The file picker is now integrated and ready to use. Test on an Android device to experience the full functionality!

---

*This package is part of the Elipse Technology Utils suite for Unity mobile development.*