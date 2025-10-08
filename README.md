# Android File Picker - Unity Package

**Simple Android file picker for Unity - Ready to use!**

## 🚀 Installation Options

### Option 1: Manual Install (No Warnings)
1. **Download:** `ManualInstall/Assets/` folder from this repository
2. **Copy to your project:** 
   - `UnityServiceBridge.aar` → `YourProject/Assets/Plugins/Android/`
   - `AndroidFilePicker.cs` → `YourProject/Assets/Scripts/`
3. **Done!** No meta file warnings, clean integration

### Option 2: Unity Package Manager (Git)
```
https://github.com/Sena1996/AndroidFilePickerPlugin.git?path=/UnityPackage
```
*(Note: May show harmless meta file warnings)*

## 📦 What's This Repository

This repository contains the **Unity Package** for Android file picking and Google authentication.

**Structure:**
- `UnityPackage/` - The Unity package (this is what you install)
- `LICENSE` - MIT License  
- `README.md` - This file

## 🎯 Super Simple Usage

```csharp
// Pick files
AndroidFilePicker.PickImage();
AndroidFilePicker.PickVideo();
AndroidFilePicker.PickFile();

// Google Authentication
AndroidFilePicker.SignInWithGoogle("your-client-id.apps.googleusercontent.com");

// Handle results
AndroidFilePicker.OnFileSelected += (result) => {
    if (result.success) {
        Debug.Log($"File: {result.name}, Size: {result.size}");
    }
};

AndroidFilePicker.OnGoogleAuth += (result) => {
    if (result.success) {
        Debug.Log($"Signed in as: {result.email}");
    }
};
```

## 📱 Features

- ✅ **Simple API** - One line to pick files
- ✅ **Pick images, videos, documents** 
- ✅ **Google authentication**
- ✅ **No complex setup** required
- ✅ **No assemblies** or namespaces
- ✅ **Works on Android 6.0+**
- ✅ **Store compliant** (GDPR, COPPA)

## 🔧 Setup

1. **Install package** using URL above
2. **Add to GameObject:**
   ```csharp
   public class MyScript : MonoBehaviour {
       void Start() {
           AndroidFilePicker.PickImage();
       }
   }
   ```
3. **Build for Android** and test!

## 📖 Complete Documentation

See `UnityPackage/README.md` for complete documentation, examples, and advanced usage.

## 🏪 Store Ready

- ✅ **Google Play Store** compliant
- ✅ **No internet permissions** required  
- ✅ **Privacy first** - no data collection
- ✅ **Automatic cleanup** - files deleted after use
- ✅ **Security validation** - malware protection

---
*Simple Unity package by Rushikesh*