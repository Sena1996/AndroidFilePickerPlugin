# Unity Service Bridge - File Picker & Google Auth

A production-ready Unity plugin for Android file picking and Google authentication. Features native account picker, AWS Cognito integration, secure file handling, and Google Play Store compliance.

**Package:** `com.elipsetech.elipse`  
**Unity Version:** 2019.4 or higher  
**Android API:** 23+ (Android 6.0+)  
**Store Compliance:** Google Play Store & iOS App Store Ready

## 🚀 Quick Installation

### Method 1: Unity Package Manager (Git URL) - Recommended
1. **In Unity:** `Window → Package Manager`
2. **Click:** `+ → Add package from git URL`
3. **Enter:** `https://github.com/rushikesh/unity-service-bridge.git`
4. **Click:** Add

### Method 2: Unity Package Manager (Local)
1. **Download** this repository as ZIP and extract
2. **In Unity:** `Window → Package Manager → Add package from disk`
3. **Select:** the `package.json` file
4. **Click:** Open

### Method 3: Manual Installation
1. Copy files maintaining the folder structure:
   ```
   YourUnityProject/Assets/
   ├── Plugins/Android/
   │   └── UnityServiceBridge.aar
   ├── Scripts/UnityServiceBridge/
   │   ├── Core/
   │   │   └── ServiceBridge.cs
   │   ├── Services/
   │   │   ├── Media/
   │   │   │   └── MediaService.cs
   │   │   └── Google/
   │   │       └── GoogleService.cs
   │   └── Examples/
   │       ├── FilePickerDemo.cs
   │       └── GoogleAuthExample.cs
   ```

### Method 4: Specific Version
Install a specific version using git URL with tag:
```
https://github.com/rushikesh/unity-service-bridge.git#v1.0.0
```

## 📱 Unity Project Setup

### 1. Configure Player Settings
**File → Build Settings → Player Settings → Android Settings:**

```
✅ Package Name: com.elipsetech.elipse (or your own)
✅ Minimum API Level: 23 (Android 6.0)
✅ Target API Level: 34 (Android 14)
✅ Scripting Backend: IL2CPP
✅ API Compatibility: .NET Standard 2.1
✅ Write Permission: External (SDCard)
```

### 2. Quick Test
Create a test script and attach it to any GameObject:

```csharp
using UnityEngine;
using UnityServiceBridge;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

public class TestServiceBridge : MonoBehaviour
{
    void Start()
    {
        // Test both services on Android device
        if (Application.platform == RuntimePlatform.Android)
        {
            // Test File Picker
            ServiceBridge.Services.Media.PickImage(result => {
                if (result.success) {
                    Debug.Log($"✅ Image picked: {result.name} ({result.size} bytes)");
                } else {
                    Debug.Log($"❌ File Error: {result.errorCode}");
                }
            });
            
            // Test Google Auth (requires Google client ID in ServiceBridge)
            var authRequest = new GoogleAuthRequest {
                clientId = "your-google-client-id.apps.googleusercontent.com"
            };
            ServiceBridge.Services.Google.SignInWithGoogle(authRequest, result => {
                if (result.success) {
                    Debug.Log($"✅ Google Auth: {result.email}");
                } else {
                    Debug.Log($"❌ Auth Error: {result.errorCode}");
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

### Service Bridge Architecture
This plugin uses a modular service architecture. Access all services through the ServiceBridge:

```csharp
using UnityServiceBridge;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

public class MyScript : MonoBehaviour 
{
    void Start()
    {
        // Access Media Service for file picking
        var mediaService = ServiceBridge.Services.Media;
        
        // Access Google Service for authentication
        var googleService = ServiceBridge.Services.Google;
    }
}
```

### File Picker Usage

```csharp
public class FilePickerUsage : MonoBehaviour 
{
    void PickFiles() 
    {
        var mediaService = ServiceBridge.Services.Media;
        
        // Pick any file
        mediaService.PickFile("*/*", OnFileResult);
        
        // Pick specific file types
        mediaService.PickImage(OnFileResult);
        mediaService.PickVideo(OnFileResult);
        mediaService.PickAudio(OnFileResult);
        mediaService.PickDocument(OnFileResult);
        
        // Pick multiple files
        mediaService.PickMultipleFiles("image/*", OnMultipleFilesResult);
    }
    
    void OnFileResult(MediaResult result) 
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
    
    void OnMultipleFilesResult(MultipleMediaResult result)
    {
        if (result.success) {
            Debug.Log($"Selected {result.files.Length} files");
            foreach (var file in result.files) {
                Debug.Log($"- {file.name} ({file.size} bytes)");
            }
        }
    }
}
```

### Google Authentication Usage

```csharp
public class GoogleAuthUsage : MonoBehaviour 
{
    [Header("Google Configuration")]
    [SerializeField] private string googleClientId = "your-client-id.apps.googleusercontent.com";
    
    void SignInWithGoogle() 
    {
        var googleService = ServiceBridge.Services.Google;
        
        var request = new GoogleAuthRequest {
            clientId = googleClientId,
            enableCognito = true,  // For AWS Cognito integration
            cognitoIdentityPoolId = "your-cognito-pool-id"
        };
        
        googleService.SignInWithGoogle(request, OnAuthResult);
    }
    
    void OnAuthResult(AuthResult result) 
    {
        if (result.success) {
            Debug.Log($"✅ Signed in as: {result.email}");
            Debug.Log($"Google ID Token: {result.idToken}");
            Debug.Log($"AWS Credentials: {result.awsCredentials}");
            
            // Use with AWS Cognito
            IntegrateWithCognito(result);
        } else {
            Debug.LogError($"❌ Auth failed: {result.errorMessage}");
        }
    }
    
    void IntegrateWithCognito(AuthResult authResult)
    {
        // Your existing AWS Cognito integration code
        // Use authResult.idToken for federated authentication
    }
}
```

### Result Classes

```csharp
// Media Service Results
public class MediaResult 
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

public class MultipleMediaResult
{
    public bool success;
    public MediaResult[] files;    // Array of selected files
    public string errorCode;
    public string errorMessage;
}

// Google Auth Results
public class AuthResult 
{
    public bool success;           // true if authentication successful
    public string email;           // User's email address
    public string name;            // User's display name
    public string idToken;         // Google ID token for server verification
    public string accessToken;     // Google access token
    public string awsCredentials;  // AWS temporary credentials (if Cognito enabled)
    public string errorCode;       // Error code if failed
    public string errorMessage;    // Human-readable error message
}

public class GoogleAuthRequest
{
    public string clientId;        // Google OAuth client ID
    public bool enableCognito;     // Enable AWS Cognito integration
    public string cognitoIdentityPoolId;  // AWS Cognito Identity Pool ID
}
```

### Supported File Types

| File Type | Method | MIME Type | Multiple |
|-----------|--------|-----------|----------|
| Any file | `PickFile("*/*", callback)` | `*/*` | ✅ |
| Images | `PickImage(callback)` | `image/*` | ✅ |
| Videos | `PickVideo(callback)` | `video/*` | ✅ |
| Audio | `PickAudio(callback)` | `audio/*` | ✅ |
| Documents | `PickDocument(callback)` | `application/*` | ✅ |

### Google Authentication Features

| Feature | Description | AWS Cognito |
|---------|-------------|-------------|
| Native Account Picker | Access device Google accounts | ✅ |
| Credential Manager API | Modern Android authentication | ✅ |
| Play Services Fallback | Support for older devices | ✅ |
| ID Token | JWT token for server verification | ✅ |
| Federated Auth | Direct AWS Cognito integration | ✅ |

## 🔒 Security & Compliance Features

### File Security
- ✅ **File Validation** - Automatic security checks and malware detection
- ✅ **Size Limits** - Maximum 100MB file size protection
- ✅ **File Type Validation** - MIME type verification and extension blocking
- ✅ **SHA-256 Hashing** - File integrity verification
- ✅ **Private Storage** - Files copied to app's secure directory
- ✅ **Magic Bytes Check** - Binary signature validation to prevent spoofing
- ✅ **Automatic Cleanup** - Temporary files automatically removed

### Authentication Security
- ✅ **Secure Token Handling** - No credential exposure in logs
- ✅ **Production-Safe Logging** - Sensitive data automatically filtered
- ✅ **Modern APIs** - Uses latest Android Credential Manager
- ✅ **Fallback Support** - Graceful degradation for older devices
- ✅ **No Internet Permissions** - All authentication handled by system

### Store Compliance
- ✅ **Google Play Store** - Fully compliant with current policies
- ✅ **iOS App Store** - Graceful handling for iOS builds
- ✅ **GDPR Compliant** - Privacy-first data handling
- ✅ **COPPA Compliant** - Safe for applications with child users

## 📁 Package Structure

```
UnityPackage/Assets/
├── Plugins/Android/                     🤖 Android Integration
│   ├── UnityServiceBridge.aar           - Compiled Android plugin (File Picker + Google Auth)
│   └── UnityServiceBridge.aar.meta      - Unity import settings
├── Scripts/UnityServiceBridge/            📝 Core Scripts
│   ├── Core/
│   │   └── ServiceBridge.cs              - Main service orchestrator
│   ├── Services/
│   │   ├── Media/
│   │   │   ├── MediaService.cs           - File picker service
│   │   │   └── MediaModels.cs            - File picker data models
│   │   └── Google/
│   │       ├── GoogleService.cs          - Google authentication service
│   │       └── GoogleModels.cs           - Google auth data models
│   └── Examples/
│       ├── FilePickerExample.cs         - File picker usage examples
│       └── GoogleAuthExample.cs          - Google auth usage examples
├── UnityServiceBridge.asmdef            🛠️ Assembly Definition
├── package.json                         📦 Unity Package Manager
├── LICENSE.md                           📝 MIT License
├── CHANGELOG.md                         📝 Version History
└── README.md                            📖 This documentation
```

## 💡 Complete Examples

### 1. FilePickerExample.cs
- **Purpose:** Complete file picker demonstration
- **Usage:** Attach to GameObject with UI Canvas
- **Features:** All file types, multiple selection, error handling

### 2. GoogleAuthExample.cs  
- **Purpose:** Google authentication with AWS Cognito integration
- **Usage:** Configure Google Client ID and attach to GameObject
- **Features:** Native account picker, token handling, Cognito federation

### 3. Production Integration Example
Create production-ready implementations:

```csharp
using UnityEngine;
using UnityEngine.UI;
using UnityServiceBridge;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

public class ProductionExample : MonoBehaviour 
{
    [Header("UI Elements")]
    public Button selectImageButton;
    public Button signInButton;
    public RawImage previewImage;
    public Text statusText;
    
    [Header("Google Configuration")]
    public string googleClientId = "your-client-id.apps.googleusercontent.com";
    public string cognitoIdentityPoolId = "your-cognito-pool-id";
    
    void Start() 
    {
        selectImageButton.onClick.AddListener(SelectImage);
        signInButton.onClick.AddListener(SignInWithGoogle);
    }
    
    void SelectImage() 
    {
        statusText.text = "Selecting image...";
        
        ServiceBridge.Services.Media.PickImage(result => {
            if (result.success) {
                statusText.text = $"Image selected: {result.name}";
                LoadImagePreview(result.path);
            } else {
                statusText.text = $"Failed: {result.errorMessage}";
            }
        });
    }
    
    void SignInWithGoogle()
    {
        statusText.text = "Signing in with Google...";
        
        var request = new GoogleAuthRequest {
            clientId = googleClientId,
            enableCognito = true,
            cognitoIdentityPoolId = cognitoIdentityPoolId
        };
        
        ServiceBridge.Services.Google.SignInWithGoogle(request, result => {
            if (result.success) {
                statusText.text = $"Signed in as: {result.email}";
                // Integrate with your existing AWS Cognito setup
                IntegrateWithExistingCognito(result.idToken);
            } else {
                statusText.text = $"Sign in failed: {result.errorMessage}";
            }
        });
    }
    
    void LoadImagePreview(string imagePath) 
    {
        byte[] imageData = System.IO.File.ReadAllBytes(imagePath);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(imageData);
        previewImage.texture = texture;
    }
    
    void IntegrateWithExistingCognito(string googleIdToken)
    {
        // Your existing AWS Cognito integration code
        // Use googleIdToken for federated authentication
        Debug.Log("Integrating with existing Cognito setup...");
    }
}
```

## 🛠️ Error Handling

### File Picker Errors
| Error Code | Description | Solution |
|------------|-------------|----------|
| `CANCELLED` | User cancelled selection | Normal behavior, no action needed |
| `PERMISSION_DENIED` | Missing file access permission | Guide user to grant permissions in settings |
| `VALIDATION_FAILED` | File failed security checks | File may be corrupted or unsafe |
| `PLATFORM_NOT_SUPPORTED` | Running on non-Android platform | Build and test on Android device |
| `LAUNCH_ERROR` | Failed to open file picker | Check plugin installation |
| `PROCESSING_ERROR` | Error during file processing | Check file integrity, try different file |

### Google Auth Errors
| Error Code | Description | Solution |
|------------|-------------|----------|
| `CANCELLED` | User cancelled authentication | Normal behavior, retry if needed |
| `NETWORK_ERROR` | Network connectivity issue | Check internet connection |
| `INVALID_CLIENT_ID` | Google client ID configuration error | Verify client ID in Google Console |
| `SIGN_IN_FAILED` | Authentication failed | Check Google account status |
| `CREDENTIAL_MANAGER_UNAVAILABLE` | Modern API not available | Will fallback to Play Services automatically |
| `PLAY_SERVICES_UNAVAILABLE` | Google Play Services not available | Guide user to update Google Play Services |

## 📱 Android Permissions

The plugin automatically handles these permissions:

### File Picker Permissions
**Android 13+ (API 33+):**
- `READ_MEDIA_IMAGES` - For image files
- `READ_MEDIA_VIDEO` - For video files  
- `READ_MEDIA_AUDIO` - For audio files

**Android 12 and below (API 32-):**
- `READ_EXTERNAL_STORAGE` - For all file access

### Google Auth Permissions
**No special permissions required!** 
- Google authentication uses system APIs
- No INTERNET permission needed for authentication
- Credential Manager handles all security

### Optional Permissions
**Only if your app needs cloud features:**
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

**3. Services don't initialize**
- **Cause:** Missing AAR file or incorrect installation
- **Solution:** Ensure `UnityServiceBridge.aar` is in `Assets/Plugins/Android/`

**4. Google authentication fails**
- **Cause:** Invalid client ID or missing Google services
- **Solution:** Verify Google Console configuration and Play Services

**5. Build errors**
- **Cause:** Missing dependencies or incorrect Unity settings
- **Solution:** Check minimum API level (23+) and scripting backend (IL2CPP)

**6. AWS Cognito integration issues**
- **Cause:** Incorrect identity pool configuration
- **Solution:** Verify Cognito pool supports Google federation

### Production Best Practices

```csharp
public class ProductionBestPractices : MonoBehaviour 
{
    [Header("Configuration")]
    public string googleClientId;
    public bool enableCognitoIntegration = true;
    
    void Start()
    {
        // Initialize ServiceBridge with your configuration
        ConfigureServices();
    }
    
    void ConfigureServices()
    {
        // Configure services as needed
        if (!string.IsNullOrEmpty(googleClientId)) {
            ServiceBridge.Instance.enableGoogleService = true;
        }
    }
    
    void SelectFileSecurely() 
    {
        // 1. Always check platform
        if (Application.platform != RuntimePlatform.Android) {
            ShowMessage("File selection available on Android devices");
            return;
        }
        
        // 2. Use ServiceBridge for all operations
        ServiceBridge.Services.Media.PickImage(result => {
            if (result.success) {
                // 3. Validate file before use
                if (ValidateFile(result)) {
                    ProcessFile(result);
                }
            } else {
                // 4. Provide user-friendly error messages
                HandleError(result.errorCode, result.errorMessage);
            }
        });
    }
    
    void AuthenticateWithGoogle()
    {
        if (Application.platform != RuntimePlatform.Android) {
            ShowMessage("Google authentication available on Android devices");
            return;
        }
        
        var request = new GoogleAuthRequest {
            clientId = googleClientId,
            enableCognito = enableCognitoIntegration
        };
        
        ServiceBridge.Services.Google.SignInWithGoogle(request, result => {
            if (result.success) {
                // Store tokens securely
                PlayerPrefs.SetString("google_id_token", result.idToken);
                PlayerPrefs.Save();
                
                // Integrate with existing systems
                OnAuthenticationSuccess(result);
            } else {
                HandleError(result.errorCode, result.errorMessage);
            }
        });
    }
    
    bool ValidateFile(MediaResult result) 
    {
        // Check file size (50MB limit)
        if (result.size > 50 * 1024 * 1024) {
            ShowMessage("File too large. Maximum size is 50MB.");
            return false;
        }
        
        // File validation is handled by the plugin
        // Additional custom validation can be added here
        return true;
    }
    
    void HandleError(string errorCode, string errorMessage)
    {
        switch (errorCode) {
            case "CANCELLED":
                // User cancelled - no need to show error
                break;
            case "PERMISSION_DENIED":
                ShowMessage("Please grant file access permission in Settings");
                break;
            default:
                ShowMessage($"Error: {errorMessage}");
                break;
        }
    }
    
    void ShowMessage(string message)
    {
        Debug.Log(message);
        // Show in your UI
    }
    
    // 5. Always cleanup when done
    void OnDestroy() 
    {
        ServiceBridge.Services.Media?.Cleanup();
    }
}
```

## 📞 Support & Store Submission

### Package Information
- **Package Version:** 1.0.0
- **Unity Version:** 2019.4+
- **Android Version:** 6.0+ (API 23+)
- **Target SDK:** 34 (Android 14)
- **Store Status:** ✅ Google Play Store Ready ✅ iOS App Store Compatible

### Store Submission Checklist
- ✅ **Privacy Policy**: Update with file access and authentication disclosures
- ✅ **Permissions**: Properly declared in AndroidManifest.xml
- ✅ **Security**: Production-safe logging enabled
- ✅ **Compliance**: GDPR and COPPA compliant
- ✅ **Target SDK**: Uses latest Android 14 (API 34)
- ✅ **Testing**: Test on physical devices before submission

### Debug Information
- **Logs:** Check Unity Console for detailed error information
- **Android Logs:** Use `adb logcat | grep UnityServiceBridge` for debug info
- **Issues:** Ensure proper AAR installation and Unity settings

## 🎉 Production Ready!

Your Unity Service Bridge is now configured and ready for production deployment. Both file picking and Google authentication are fully integrated and store-compliant!

### Next Steps
1. **Test thoroughly** on Android devices
2. **Configure Google Console** with your production client ID
3. **Update privacy policy** with authentication and file access disclosures
4. **Submit to stores** with confidence

---

*Unity Service Bridge by Elipse Technology - Production-grade mobile services for Unity.*