# Android Plugin Files

This folder contains the Android-specific files required for the File Picker plugin.

## 📦 Files

### AndroidFilePickerPlugin.aar
**Type:** Android Archive Library  
**Purpose:** Compiled Android plugin containing the file picker implementation  
**Package:** `com.elipseTechnology.sena.devApp.template.utils`

**Contents:**
- `SecureFilePicker.java` - Main file picker class
- `FilePickerFragment.java` - Fragment for handling file selection results
- `PermissionManager.java` - Runtime permission handling
- `FileSecurityValidator.java` - File validation and security checks
- `CryptoManager.java` - File hashing and cryptographic operations
- `SecurityConfig.java` - Security configuration constants

### AndroidManifest.xml
**Type:** Android Manifest Fragment  
**Purpose:** Declares required permissions for file access

**Permissions Declared:**
```xml
<!-- Android 13+ (API 33+) - Granular media permissions -->
<uses-permission android:name="android.permission.READ_MEDIA_IMAGES" />
<uses-permission android:name="android.permission.READ_MEDIA_VIDEO" />
<uses-permission android:name="android.permission.READ_MEDIA_AUDIO" />

<!-- Android 12 and below (API 32-) -->
<uses-permission android:name="android.permission.READ_EXTERNAL_STORAGE"
    android:maxSdkVersion="32" />

<!-- Always required -->
<uses-permission android:name="android.permission.INTERNET" />
<uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
```

## 🔧 Integration Details

### Unity Integration
These files are automatically processed by Unity when building for Android:

1. **AAR Processing**: Unity extracts the AAR and includes its contents in the final APK
2. **Manifest Merging**: Unity merges the AndroidManifest.xml with your app's manifest
3. **Permission Handling**: Runtime permissions are automatically requested by the plugin

### Android Project Structure
The AAR contains this internal structure:
```
AndroidFilePickerPlugin.aar
├── classes.jar                          - Compiled Java classes
├── AndroidManifest.xml                  - Plugin manifest
├── proguard.txt                         - ProGuard rules
└── res/                                 - Android resources (if any)
```

### Package Hierarchy
```
com.elipseTechnology.sena.devApp.template.utils
├── core/                                - Shared components
│   ├── CryptoManager                    - File hashing utilities
│   └── SecurityConfig                   - Security constants
└── filepicker/                          - File picker components
    ├── SecureFilePicker                 - Main plugin class
    ├── FilePickerFragment               - Result handling
    ├── PermissionManager                - Permission management
    └── FileSecurityValidator            - File validation
```

## ⚙️ Technical Specifications

### Build Configuration
- **Compile SDK:** 34 (Android 14)
- **Min SDK:** 23 (Android 6.0)
- **Target SDK:** 34
- **Build Tools:** 35.0.0

### Dependencies
- `androidx.appcompat:appcompat:1.6.1`
- `androidx.core:core:1.10.1`
- `androidx.documentfile:documentfile:1.0.1`
- Unity classes (provided at runtime)

### Security Features
- File validation with magic byte checking
- SHA-256 file hashing for integrity verification
- Size limits (100MB maximum)
- Malicious file detection
- Private storage isolation

## 🚨 Important Notes

### Unity Player Settings
Ensure these settings for proper integration:
```
✅ Package Name: Must match or be compatible with plugin package
✅ Min API Level: 23 or higher
✅ Target API Level: 34 (recommended)
✅ Scripting Backend: IL2CPP
```

### ProGuard/R8 Compatibility
The plugin includes ProGuard rules to prevent code obfuscation issues:
```
-keep class com.elipseTechnology.sena.devApp.template.utils.** { *; }
-keep class com.unity3d.player.** { *; }
```

### Permission Behavior
- **Android 13+**: Requests granular media permissions based on file type
- **Android 12-**: Requests READ_EXTERNAL_STORAGE permission
- **Runtime**: Permissions requested automatically with user-friendly dialogs

## 🔍 Troubleshooting

### Common Issues

**1. Plugin not found errors**
- Ensure AAR is in `Assets/Plugins/Android/` folder
- Check Unity has processed the AAR (look in Temp/gradleOut)

**2. Permission denied errors**  
- Verify AndroidManifest.xml is in `Assets/Plugins/Android/`
- Check app permissions in device settings

**3. Build failures**
- Ensure Min API Level is 23 or higher
- Check for conflicting permissions in your main manifest

**4. Runtime crashes**
- Verify package name compatibility
- Check Unity console for detailed error messages

### Verification Steps
1. **Build Project**: Check Unity console for AAR processing messages
2. **Check APK**: Extract and verify plugin files are included
3. **Test Permissions**: Verify permissions are requested at runtime
4. **Monitor Logs**: Use Android Studio logcat for detailed debugging

## 📱 Platform Requirements

- **Unity Version:** 2020.3 or higher
- **Android API:** 23+ (Android 6.0+)  
- **Architecture:** ARM64, ARMv7 (IL2CPP)
- **Storage:** Minimum 10MB free space for temporary files

## 📝 Version Information

- **Plugin Version:** 1.0.0
- **Build Date:** Latest
- **Compatibility:** Unity 2020.3+ / Android 6.0+
- **Package:** com.elipseTechnology.sena.devApp.template.utils

---

*These files are automatically processed by Unity - no manual configuration required.*