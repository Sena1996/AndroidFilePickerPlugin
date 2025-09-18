# AndroidFilePickerPlugin for Unity

Secure file picker plugin for Unity Android apps with advanced security features.

## 📦 Package Contents

- `AndroidFilePickerPlugin.aar` - Main plugin library
- `FilePicker.cs` - Core Unity script
- `FilePickerDemo.cs` - Full demo with UI
- `QuickStartExample.cs` - Minimal example
- `AndroidManifest.xml` - Required permissions

## 🚀 Quick Setup (5 steps)

### 1. Copy Files to Unity Project

```
YourUnityProject/
├── Assets/
│   ├── Plugins/Android/
│   │   ├── AndroidFilePickerPlugin.aar     ← Copy this
│   │   └── AndroidManifest.xml             ← Copy this
│   └── Scripts/
│       ├── FilePicker.cs                   ← Copy this
│       ├── FilePickerDemo.cs               ← Copy this (optional)
│       └── QuickStartExample.cs            ← Copy this (optional)
```

### 2. Unity Player Settings

**File → Build Settings → Player Settings → Android Settings:**

```
Package Name: com.elipse.filepicker.plugin
Minimum API Level: 23
Target API Level: Automatic (highest installed)
Scripting Backend: IL2CPP
API Compatibility Level: .NET Standard 2.1
```

### 3. Quick Test Code

```csharp
// Attach this to any GameObject
using UnityEngine;

public class TestFilePicker : MonoBehaviour
{
    void Start()
    {
        // Pick any file
        FilePicker.Instance.PickFile("*/*", (result) => {
            if (result.success) {
                Debug.Log($"File: {result.name}, Size: {result.size}");
            } else {
                Debug.Log($"Error: {result.errorCode}");
            }
        });
    }
}
```

### 4. Build and Test

1. **File → Build Settings**
2. **Switch Platform → Android**
3. **Build and Run**
4. **Grant permissions when prompted**
5. **Test file picking**

### 5. Production Usage

```csharp
// Get FilePicker instance
var filePicker = FilePicker.Instance;

// Pick specific file types
filePicker.PickImage(result => { /* handle image */ });
filePicker.PickVideo(result => { /* handle video */ });
filePicker.PickAudio(result => { /* handle audio */ });
filePicker.PickDocument(result => { /* handle document */ });

// Pick with custom MIME type
filePicker.PickFile("application/pdf", result => { /* handle PDF */ });

// Clean up temporary files
filePicker.Cleanup();
```

## 📋 File Result Properties

```csharp
public class FileResult
{
    public bool success;           // true if file picked successfully
    public string path;            // Full path to the picked file
    public string name;            // File name
    public long size;              // File size in bytes
    public string hash;            // SHA-256 hash for verification
    public string errorCode;       // Error code if failed
    public string errorMessage;    // Error description
    public long timestamp;         // Selection timestamp
}
```

## 🎯 MIME Types

| File Type | MIME Type | Example |
|-----------|-----------|---------|
| Any file | `*/*` | All files |
| Images | `image/*` | JPG, PNG, GIF, WebP |
| Videos | `video/*` | MP4, AVI, MOV |
| Audio | `audio/*` | MP3, WAV, OGG |
| Documents | `application/*` | PDF, DOC, XLS |
| PDF only | `application/pdf` | PDF files only |
| Images (JPEG) | `image/jpeg` | JPEG images only |

## 🔒 Security Features

- ✅ File validation and security checks
- ✅ SHA-256 hash verification
- ✅ Size limits (100MB max)
- ✅ MIME type validation
- ✅ Malicious file detection
- ✅ Secure private storage
- ✅ Automatic cleanup

## 🛠️ Error Codes

| Error Code | Description | Solution |
|------------|-------------|----------|
| `CANCELLED` | User cancelled selection | Normal user action |
| `PERMISSION_DENIED` | No file access permission | Grant permissions in settings |
| `VALIDATION_FAILED` | File failed security checks | Try a different file |
| `PLATFORM_NOT_SUPPORTED` | Not on Android | Build for Android |
| `LAUNCH_ERROR` | Failed to open picker | Check plugin installation |
| `PARSE_ERROR` | Invalid response format | Check plugin compatibility |

## 🧪 Testing

1. **Editor**: Shows platform not supported message
2. **Android Device**: Full functionality
3. **Permissions**: Auto-requested when needed
4. **File Types**: Test with different MIME types

## 📱 Android Permissions

The plugin automatically handles these permissions:

- `READ_MEDIA_IMAGES` (Android 13+)
- `READ_MEDIA_VIDEO` (Android 13+)
- `READ_MEDIA_AUDIO` (Android 13+)
- `READ_EXTERNAL_STORAGE` (Android 12-)

## 🎉 You're Ready!

Your secure file picker is now integrated and ready to use!

For questions or issues, check the Unity console for detailed logs.