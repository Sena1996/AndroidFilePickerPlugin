# Android File Picker - Simple Unity Package

## 🚀 Quick Start (3 Steps)

### 1. Installation
**Unity Package Manager:**
```
https://github.com/Sena1996/AndroidFilePickerPlugin.git?path=/UnityPackage
```

### 2. Usage
Drop `SimpleExample.cs` on any GameObject or call directly:

```csharp
// Pick files
AndroidFilePicker.PickImage();
AndroidFilePicker.PickVideo();
AndroidFilePicker.PickFile();

// Google Authentication
AndroidFilePicker.SignInWithGoogle("your-client-id.apps.googleusercontent.com");

// Subscribe to results
AndroidFilePicker.OnFileSelected += (result) => {
    if (result.success) {
        Debug.Log($"File: {result.name}, Size: {result.size}");
    }
};
```

### 3. Build Settings
- **Platform:** Android
- **Minimum API:** 23 (Android 6.0)
- **Target API:** 34 (Android 14)

## 📱 Features
- ✅ File picking (images, videos, documents)
- ✅ Google authentication
- ✅ Security validation
- ✅ No permissions needed (uses Storage Access Framework)
- ✅ Works on Android 6.0+

## 🎯 Simple API
- `AndroidFilePicker.PickImage()` - Pick image
- `AndroidFilePicker.PickVideo()` - Pick video  
- `AndroidFilePicker.PickFile()` - Pick any file
- `AndroidFilePicker.SignInWithGoogle(clientId)` - Google auth

## 📦 What's Included
- `AndroidFilePicker.cs` - Main plugin script
- `SimpleExample.cs` - Complete usage example
- `UnityServiceBridge.aar` - Android native library

## 🔧 That's It!
No complex setup, no assemblies, no namespaces. Just simple, plug-and-play functionality!

---
*by Rushikesh - Production-ready Unity plugin for Android*