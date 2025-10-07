# File Picker Usage Examples

This folder contains complete examples showing how to use the File Picker plugin in different scenarios.

## 📝 Available Examples

### 1. QuickStartExample.cs
**Purpose:** Minimal usage example for quick testing

**Features:**
- ✅ Simple file selection with configurable MIME type
- ✅ Keyboard input (Press Space to pick file)
- ✅ Console logging of results
- ✅ Basic error handling
- ✅ Context menu methods for different file types

**Usage:**
1. Attach `QuickStartExample` script to any GameObject
2. Configure `mimeType` in inspector (default: `*/*`)
3. Build and run on Android device
4. Press Space to pick files or use Context Menu in Inspector

**Code Example:**
```csharp
using UnityServiceBridge.Services.Media;

public class QuickStartExample : MonoBehaviour 
{
    public string mimeType = "*/*";
    
    void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            PickFile();
        }
    }
    
    public void PickFile() {
        FilePicker.Instance.PickFile(mimeType, OnFileResult);
    }
}
```

### 2. FilePickerDemo.cs  
**Purpose:** Complete UI demonstration with all features

**Features:**
- ✅ Full UI with buttons for different file types
- ✅ Visual result display with file information
- ✅ Status updates during selection process
- ✅ Comprehensive error handling
- ✅ File size formatting and timestamp display
- ✅ Cleanup functionality

**Usage:**
1. Create a Canvas in your scene
2. Attach `FilePickerDemo` script to GameObject with Canvas
3. Create UI buttons and text elements
4. Assign UI references in inspector:
   - `pickAnyFileButton` - Button for any file
   - `pickImageButton` - Button for images
   - `pickVideoButton` - Button for videos
   - `pickAudioButton` - Button for audio
   - `pickDocumentButton` - Button for documents  
   - `pickPDFButton` - Button for PDFs
   - `cleanupButton` - Button for cleanup
   - `resultText` - Text for showing results
   - `statusText` - Text for showing status
5. Build and test on Android device

**UI Setup Example:**
```csharp
// In your UI setup
Button imageBtn = CreateButton("Pick Image");
Text resultTxt = CreateText("Results will appear here");

FilePickerDemo demo = GetComponent<FilePickerDemo>();
demo.pickImageButton = imageBtn;
demo.resultText = resultTxt;
```

## 🚀 Getting Started

### Step 1: Choose Your Example
- **New to file picker?** Start with `QuickStartExample.cs`
- **Need UI integration?** Use `FilePickerDemo.cs`
- **Custom implementation?** Study both examples and create your own

### Step 2: Copy and Customize
1. Copy the example script to your project
2. Attach to appropriate GameObject
3. Customize for your specific needs
4. Test on Android device

### Step 3: Understand the Pattern
All examples follow this pattern:
```csharp
// 1. Check platform (Android only)
if (Application.platform == RuntimePlatform.Android) {
    
    // 2. Call file picker method
    FilePicker.Instance.PickFile("*/*", result => {
        
        // 3. Handle result
        if (result.success) {
            // Process successful file selection
            ProcessFile(result);
        } else {
            // Handle error or cancellation
            HandleError(result.errorCode);
        }
    });
}
```

## 💡 Common Use Cases

### Image Gallery App
```csharp
public void SelectProfilePicture() 
{
    FilePicker.Instance.PickImage(result => {
        if (result.success && IsImageFile(result.name)) {
            LoadImageAsProfilePicture(result.path);
        }
    });
}
```

### Document Viewer
```csharp
public void OpenDocument() 
{
    FilePicker.Instance.PickDocument(result => {
        if (result.success) {
            OpenDocumentViewer(result.path, result.name);
        }
    });
}
```

### Media Player
```csharp
public void AddMediaFile() 
{
    FilePicker.Instance.PickVideo(result => {
        if (result.success) {
            AddToPlaylist(result.path, result.name);
        }
    });
}
```

## ⚠️ Important Notes

### Platform Requirements
- ✅ **Android Device Required** - Examples won't work in Unity Editor
- ✅ **API Level 23+** - Android 6.0 or higher
- ✅ **Permissions** - Will be requested automatically

### Testing Checklist
- [ ] Build for Android platform
- [ ] Test on physical device (not emulator)
- [ ] Grant permissions when prompted
- [ ] Check Unity Console for debug messages
- [ ] Test different file types
- [ ] Test error scenarios (cancellation, permission denial)

### Best Practices
1. **Always check platform** before calling file picker
2. **Handle all result cases** (success, error, cancellation)
3. **Validate files** before processing (size, type, etc.)
4. **Cleanup resources** when done
5. **Provide user feedback** during file selection process

## 🔧 Customization Tips

### Custom File Filters
```csharp
// Specific MIME types
FilePicker.Instance.PickFile("image/jpeg", callback); // JPEG only
FilePicker.Instance.PickFile("application/pdf", callback); // PDF only
FilePicker.Instance.PickFile("text/*", callback); // Text files
```

### Custom Error Handling
```csharp
void HandleFileError(string errorCode) 
{
    switch (errorCode) {
        case "CANCELLED":
            ShowMessage("Selection cancelled");
            break;
        case "PERMISSION_DENIED":
            ShowPermissionDialog();
            break;
        case "VALIDATION_FAILED":
            ShowMessage("File is not safe to use");
            break;
        default:
            ShowMessage($"Error: {errorCode}");
            break;
    }
}
```

### Custom Result Processing
```csharp
void ProcessSelectedFile(FileResult result) 
{
    // Log file info
    Debug.Log($"Selected: {result.name} ({FormatFileSize(result.size)})");
    
    // Validate file size
    if (result.size > MAX_FILE_SIZE) {
        ShowError("File too large");
        return;
    }
    
    // Process by file type
    string extension = Path.GetExtension(result.name).ToLower();
    switch (extension) {
        case ".jpg":
        case ".png":
            ProcessImageFile(result.path);
            break;
        case ".pdf":
            ProcessPDFFile(result.path);
            break;
        default:
            ProcessGenericFile(result.path);
            break;
    }
}
```

## 📞 Need Help?

1. **Check Console** - Unity Console shows detailed error messages
2. **Review Examples** - Both examples include extensive comments
3. **Test on Device** - Always test on actual Android device
4. **Check Permissions** - Ensure app has file access permissions

## 📁 File Structure
```
Examples/
├── QuickStartExample.cs     - Minimal usage example
├── FilePickerDemo.cs        - Complete UI demo
└── README.md               - This documentation
```

---

*Copy these examples to your project and customize them for your specific needs!*