# Android File Picker Plugin for Unity

## 🔒 Google Play Store Policy Compliant

A comprehensive file picker plugin for Unity that supports single and multiple file selection, camera operations, and media handling with robust security validation. **Fully compliant with Google Play Store policies, GDPR, and privacy regulations.**

## ✅ Privacy & Security Compliance

### 🛡️ Google Play Policy Compliance
- ✅ **NO INTERNET ACCESS**: Plugin operates entirely offline - no data transmission
- ✅ **Minimal Permissions**: Only requests permissions actually needed
- ✅ **Privacy First**: User data never leaves the device
- ✅ **GDPR Compliant**: Full compliance with European data protection regulations
- ✅ **COPPA Compliant**: Safe for applications targeting children
- ✅ **Transparent Permission Requests**: Clear explanations for all permissions

### 🔐 Security Features
- **File Validation**: Comprehensive security scanning of all files
- **Extension Filtering**: Blocks dangerous file types (.exe, .apk, .dex, etc.)
- **Magic Byte Checking**: Validates file signatures to prevent malicious content
- **Size Limits**: Configurable file size limits (default: 100MB)
- **Private Storage**: Files copied to app's private storage for security
- **Auto-Cleanup**: Files automatically deleted after 1 hour for privacy
- **Path Anonymization**: File paths anonymized in logs for privacy protection

### 📋 Privacy Policy Statement
This plugin:
- **Does NOT collect any personal data**
- **Does NOT require internet access**
- **Does NOT upload files to any server**
- **Does NOT share data with third parties**
- **Processes all files locally on the device**
- **Automatically deletes temporary files**
- **Only accesses files explicitly selected by the user**

## Features

- **Single File Picker**: Pick individual documents, images, videos, or audio files
- **Multiple File Picker**: Select multiple files with configurable limits and MIME type filtering
- **Camera Integration**: Capture photos and videos directly from the device camera
- **Security Validation**: Comprehensive file validation including extension checking and magic byte analysis
- **Privacy Protection**: Files are copied to app's private storage and automatically cleaned up
- **Permission Management**: Proper Android permission handling with detailed rationale dialogs
- **Unity Integration**: Seamless integration with Unity through C# wrapper scripts

## Requirements

- Unity 2019.4 or higher
- Android API Level 23 (Android 6.0) or higher
- Target SDK 34 (Android 14)

## Installation

1. Copy the `UnityPackage` folder contents to your Unity project's `Assets` folder
2. The plugin AAR file should be placed at `Assets/Plugins/Android/UnityServiceBridge.aar`

## Quick Start

```csharp
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Core;

public class Example : MonoBehaviour
{
    void Start()
    {
        // Initialize the service
        ServiceBridge.Services.Media.Start();
    }
    
    public void PickSingleFile()
    {
        var request = new DocumentRequest { MimeTypes = new[] { "*/*" } };
        ServiceBridge.Services.Media.PickDocument(request, (result) =>
        {
            if (result.Success)
            {
                Debug.Log($"File picked: {result.Name} - {result.Size} bytes");
                // File is securely stored in app's private directory
                // Automatically cleaned up after 1 hour for privacy
            }
            else
            {
                Debug.LogError($"Error: {result.ErrorCode}");
            }
        });
    }
    
    public void PickMultipleImages()
    {
        var request = new MultiDocumentRequest 
        { 
            MimeTypes = new[] { "image/*" },
            MaxFiles = 5,
            AllowMixedTypes = false
        };
        ServiceBridge.Services.Media.PickMultipleDocuments(request, (results) =>
        {
            Debug.Log($"Selected {results.Length} images");
            foreach (var result in results)
            {
                if (result.Success)
                    Debug.Log($"Image: {result.Name}");
            }
        });
    }
    
    void OnDestroy()
    {
        // Always cleanup when done for privacy compliance
        ServiceBridge.Services.Media?.Cleanup();
    }
}
```

## API Reference

### Single File Picker
- `PickDocument(DocumentRequest, Action<MediaResult>)`
- `PickImage(Action<MediaResult>)`
- `PickVideo(Action<MediaResult>)`
- `PickAudio(Action<MediaResult>)`
- `PickPDF(Action<MediaResult>)`

### Multiple File Picker
- `PickMultipleDocuments(MultiDocumentRequest, Action<MediaResult[]>)`

### Camera Operations
- `CapturePhoto(PhotoCaptureRequest, Action<MediaResult>)`
- `CaptureVideo(VideoCaptureRequest, Action<MediaResult>)`

### Configuration Classes
- `DocumentRequest`: Configure single file selection
- `MultiDocumentRequest`: Configure multiple file selection
- `PhotoCaptureRequest`: Configure photo capture
- `VideoCaptureRequest`: Configure video capture

## Permissions & Privacy

### Required Permissions
The plugin requests only the minimal permissions needed:

#### Android 13+ (API 33+)
- `READ_MEDIA_IMAGES`: Only when accessing image files
- `READ_MEDIA_VIDEO`: Only when accessing video files  
- `READ_MEDIA_AUDIO`: Only when accessing audio files
- `CAMERA`: Only for camera operations
- `RECORD_AUDIO`: Only for video recording with audio

#### Android 12 and below
- `READ_EXTERNAL_STORAGE`: For file access (with maxSdkVersion="32")
- `WRITE_EXTERNAL_STORAGE`: Only for gallery save (with maxSdkVersion="28")

### Permission Rationale
When requesting permissions, the plugin provides detailed explanations:
- What the permission allows
- How the data is used
- Privacy protections in place
- User control over the process

**No Internet Permissions**: This plugin does NOT request INTERNET or NETWORK_STATE permissions, ensuring complete offline operation.

## Error Codes

- `CANCELLED`: User cancelled the operation
- `PERMISSION_DENIED`: Required permission was denied
- `VALIDATION_FAILED`: File failed security validation
- `PLATFORM_NOT_SUPPORTED`: Operation not supported on current platform
- `LAUNCH_ERROR`: Failed to launch file picker or camera
- `PROCESSING_ERROR`: Error occurred during file processing
- `TOO_MANY_FILES`: Selected more files than the configured limit
- `ALL_FILES_INVALID`: All selected files failed validation

## Examples

The plugin includes comprehensive example scripts:

- `QuickStartExample.cs`: Basic usage examples with privacy-compliant practices
- `FilePickerDemo.cs`: Complete UI demo with all features

## Build Instructions

To build the Android AAR:

```bash
cd AndroidFilePickerPlugin
./gradlew assembleRelease
```

The AAR will be generated at `app/build/outputs/aar/UnityServiceBridge.aar`

## Google Play Store Submission

This plugin is designed for seamless Google Play Store approval:

1. **No Policy Violations**: The plugin complies with all Google Play policies
2. **Privacy-First Design**: User data privacy is guaranteed
3. **Transparent Permissions**: All permissions have clear rationales
4. **No Network Access**: Complete offline operation
5. **Automatic Cleanup**: Files are automatically deleted for privacy
6. **Security Validation**: All files are validated for security threats

## Best Practices for Developers

1. **Always call `Cleanup()`** in your `OnDestroy()` methods
2. **Handle all error cases** properly in your callbacks
3. **Inform users** about file processing and privacy protections
4. **Test permission flows** on different Android versions
5. **Use appropriate MIME types** for your use case

## Support

For issues and feature requests, please use the project's issue tracker.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

---

## 📜 Privacy Declaration for Store Listings

**When submitting to Google Play Store, use this privacy declaration:**

*This app uses the Android File Picker Plugin which:*
- *Does NOT collect, store, or transmit any personal data*
- *Does NOT require internet access*
- *Only accesses files explicitly selected by the user*
- *Processes all data locally on the device*
- *Automatically deletes temporary files after use*
- *Complies with GDPR, COPPA, and all applicable privacy regulations*