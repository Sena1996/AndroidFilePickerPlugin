# Android File Picker - Manual Installation

## 🚀 Manual Installation (No Warnings!)

**This method eliminates all meta file warnings and provides clean integration.**

### Step 1: Download Files
1. Download the `ManualInstall/Assets/` folder from this repository
2. Or download the entire repository as ZIP

### Step 2: Copy to Unity Project
Copy the contents to your Unity project:

```
YourUnityProject/Assets/
├── Plugins/Android/
│   └── UnityServiceBridge.aar          ← Copy this
├── Scripts/
│   └── AndroidFilePicker.cs            ← Copy this  
└── Examples/
    └── SimpleExample.cs                ← Copy this (optional)
```

### Step 3: Use It!
```csharp
AndroidFilePicker.PickImage();
AndroidFilePicker.OnFileSelected += (result) => {
    Debug.Log($"File: {result.name}");
};
```

## ✅ Benefits of Manual Installation
- ❌ **No meta file warnings**
- ❌ **No package manager issues**
- ✅ **Clean Unity integration**
- ✅ **Full control over files**
- ✅ **Works with any Unity version**

## 📁 What to Copy

### Required Files:
- `Assets/Plugins/Android/UnityServiceBridge.aar` - Android plugin
- `Assets/Scripts/AndroidFilePicker.cs` - Main script

### Optional Files:
- `Assets/Examples/SimpleExample.cs` - Usage example

### File Placement in Your Project:
```
YourUnityProject/
└── Assets/
    ├── Plugins/
    │   └── Android/
    │       └── UnityServiceBridge.aar
    ├── Scripts/  (or any folder you prefer)
    │   └── AndroidFilePicker.cs
    └── Examples/  (optional)
        └── SimpleExample.cs
```

## 🎯 That's It!
No package manager, no git URLs, no meta file warnings - just copy and use!

---
*Manual installation package by Rushikesh*