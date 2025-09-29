# Elipse Technology Utils - File Picker Plugin for Unity

Secure file picker plugin for Unity Android apps with enterprise-grade security features.

**Package:** `com.elipseTechnology.sena.devApp.template.utils`

## 📦 Package Contents

```
UnityPackage/
├── README.md                               📖 Complete Unity package documentation
├── package.json                            📦 Unity Package Manager info
└── Assets/
    ├── Plugins/Android/                    🤖 Android Integration
    │   ├── AndroidFilePickerPlugin.aar     - Main plugin library  
    │   ├── AndroidManifest.xml             - Required permissions
    │   └── README.md                       - Android technical details
    ├── Scripts/ElipseTechnology/           📝 Core Scripts
    │   ├── FilePicker.cs                   - Main Unity API
    │   └── README.md                       - API documentation
    └── Examples/                           💡 Usage Examples
        ├── QuickStartExample.cs            - Minimal example
        ├── FilePickerDemo.cs               - Complete UI demo
        └── README.md                       - Examples guide & tutorials
```

## 🚀 Quick Setup (5 steps)

### 1. Copy Files to Unity Project

**Option A: Copy Entire Structure (Recommended)**
```
Copy: UnityPackage/Assets/ → YourUnityProject/Assets/
```
📖 **Documentation:** Each folder contains detailed README.md files with complete usage instructions

**Option B: Manual Copy**
```
YourUnityProject/Assets/
├── Plugins/Android/
│   ├── AndroidFilePickerPlugin.aar     ← Copy from UnityPackage/Assets/Plugins/Android/
│   └── AndroidManifest.xml             ← Copy from UnityPackage/Assets/Plugins/Android/
├── Scripts/ElipseTechnology/
│   └── FilePicker.cs                   ← Copy from UnityPackage/Assets/Scripts/ElipseTechnology/
└── Examples/ (Optional)
    ├── QuickStartExample.cs            ← Copy from UnityPackage/Assets/Examples/
    └── FilePickerDemo.cs               ← Copy from UnityPackage/Assets/Examples/
```

### 2. Unity Player Settings

**File → Build Settings → Player Settings → Android Settings:**

```
Package Name: com.elipseTechnology.sena.devApp.template.utils
Minimum API Level: 23
Target API Level: Automatic (highest installed)
Scripting Backend: IL2CPP
API Compatibility Level: .NET Standard 2.1
```

### 3. Quick Test Code

```csharp
// Attach this to any GameObject
using UnityEngine;
using ElipseTechnology.Utils;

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
using ElipseTechnology.Utils;

// Get FilePicker instance
var filePicker = FilePicker.Instance;

// Pick specific file types
filePicker.PickImage(result => { /* handle image */ });
filePicker.PickVideo(result => { /* handle video */ });
filePicker.PickAudio(result => { /* handle audio */ });
filePicker.PickDocument(result => { /* handle document */ });
filePicker.PickPDF(result => { /* handle PDF only */ });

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