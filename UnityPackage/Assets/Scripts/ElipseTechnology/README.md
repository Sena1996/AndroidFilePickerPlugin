# FilePicker Core Script

## Overview
This folder contains the main `FilePicker.cs` script - the core Unity API for the file picker plugin.

## Usage

### 1. Add Namespace
```csharp
using ElipseTechnology.Utils;
```

### 2. Get Instance
```csharp
var filePicker = FilePicker.Instance;
```

### 3. Pick Files
```csharp
// Pick any file
FilePicker.Instance.PickFile("*/*", OnFileResult);

// Pick specific types
FilePicker.Instance.PickImage(OnFileResult);
FilePicker.Instance.PickVideo(OnFileResult);
FilePicker.Instance.PickAudio(OnFileResult);
FilePicker.Instance.PickDocument(OnFileResult);
FilePicker.Instance.PickPDF(OnFileResult);
```

### 4. Handle Results
```csharp
void OnFileResult(FileResult result) 
{
    if (result.success) {
        Debug.Log($"File: {result.name}");
        Debug.Log($"Size: {result.size} bytes");
        Debug.Log($"Path: {result.path}");
        Debug.Log($"Hash: {result.hash}");
        
        // Process the file...
    } else {
        Debug.LogError($"Error: {result.errorCode}");
    }
}
```

## API Reference

### Methods
- `PickFile(mimeType, callback)` - Pick file with specific MIME type
- `PickImage(callback)` - Pick image files (JPEG, PNG, GIF, WebP)
- `PickVideo(callback)` - Pick video files (MP4, AVI, MOV, etc.)
- `PickAudio(callback)` - Pick audio files (MP3, WAV, OGG, etc.)
- `PickDocument(callback)` - Pick document files (PDF, DOC, XLS, etc.)
- `PickPDF(callback)` - Pick PDF files only
- `Cleanup()` - Clean up temporary files

### FileResult Properties
- `success` (bool) - True if file selected successfully
- `path` (string) - Full path to selected file
- `name` (string) - File name with extension
- `size` (long) - File size in bytes
- `hash` (string) - SHA-256 hash for verification
- `errorCode` (string) - Error code if failed
- `errorMessage` (string) - Human-readable error message
- `timestamp` (long) - Selection timestamp

## Android Package
**Package Name:** `com.elipseTechnology.sena.devApp.template.utils`  
**Main Class:** `com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker`

## Notes
- Only works on Android devices (not in Unity Editor)
- Requires Android API level 23+ (Android 6.0+)
- Automatically handles runtime permissions
- Files are copied to app's private storage for security
- Always call `Cleanup()` when done to free storage space

## Examples
See the `Assets/Examples/` folder for complete usage examples.