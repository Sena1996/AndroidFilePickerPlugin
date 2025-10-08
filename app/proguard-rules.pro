# UnityServiceBridge ProGuard Rules  
# Created by Elipse
# Version 2.0.0 - UnityServiceBridge architecture

#============================================
# Unity Specific Rules
#============================================
# Keep Unity Player classes
-keep class com.unity3d.player.** { *; }
-keepclassmembers class com.unity3d.player.** { *; }

# Keep Unity interfaces
-keep interface com.unity3d.player.** { *; }

#============================================
# Our Plugin Classes (CRITICAL - Unity calls these)
#============================================
# Keep all public classes in our package  
-keep public class com.elipsetech.elipse.** {
    public *;
    protected *;
}

# Specifically keep our main entry point with EXACT method signatures
-keep class com.elipsetech.elipse.media.MediaServiceBridge {
    public static com.elipsetech.elipse.media.MediaServiceBridge getInstance();
    public void pickDocument(java.lang.String, java.lang.String, java.lang.String);
    public void pickDocumentWithOptions(java.lang.String, java.lang.String, java.lang.String, boolean, boolean, int);
    public void pickMultipleDocuments(java.lang.String, java.lang.String, java.lang.String[], int, long, boolean);
    public void processSelectedFile(android.net.Uri);
    public void capturePhoto(java.lang.String, java.lang.String, java.lang.String, java.lang.String, boolean);
    public void captureVideo(java.lang.String, java.lang.String, java.lang.String, java.lang.String, int, boolean);
    public void sendCameraResult(java.lang.String, java.lang.String, java.io.File);
    public void sendCameraError(java.lang.String, java.lang.String, java.lang.String, java.lang.String);
    public void sendMultipleFileResults(java.lang.String, java.lang.String, org.json.JSONArray);
    public void cleanup();
    public java.lang.String getBridgeInfo();
}

# Keep PermissionManager with EXACT method signatures
-keep class com.elipsetech.elipse.media.PermissionManager {
    public <init>(android.content.Context);
    public void requestPermission(java.lang.String, java.lang.String, com.elipsetech.elipse.media.PermissionManager$PermissionCallback);
    public static void onRequestPermissionsResult(int, java.lang.String[], int[]);
    public boolean isPermissionPermanentlyDenied(java.lang.String);
    public void openAppSettings();
}

# Keep PermissionCallback interface
-keep interface com.elipsetech.elipse.media.PermissionManager$PermissionCallback {
    void onResult(boolean);
}

# Keep MediaPickerFragment with EXACT methods
-keep class com.elipsetech.elipse.media.MediaPickerFragment {
    public <init>();
    public void setMediaServiceBridge(com.elipsetech.elipse.media.MediaServiceBridge);
    public void setPickerIntent(android.content.Intent);
    public void onCreate(android.os.Bundle);
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep CameraManager with EXACT methods
-keep class com.elipsetech.elipse.media.CameraManager {
    public <init>(android.content.Context, android.app.Activity);
    public void capturePhoto(java.lang.String, java.lang.String, java.lang.String, java.lang.String, boolean);
    public void captureVideo(java.lang.String, java.lang.String, java.lang.String, java.lang.String, int, boolean);
    public void processCameraResult(int, int, android.content.Intent, java.lang.String, java.lang.String);
    public void cleanup();
}

# Keep CameraFragment with EXACT methods
-keep class com.elipsetech.elipse.media.CameraFragment {
    public <init>();
    public void setCameraManager(com.elipsetech.elipse.media.CameraManager);
    public void setCameraIntent(android.content.Intent);
    public void setOperationType(java.lang.String);
    public void setGameObjectAndCallback(java.lang.String, java.lang.String);
    public void onCreate(android.os.Bundle);
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep FileSecurityValidator with EXACT methods
-keep class com.elipsetech.elipse.media.FileSecurityValidator {
    public <init>(android.content.Context);
    public boolean validateFile(java.io.File);
    public java.lang.String getMimeType(java.io.File);
}

# Keep CryptoManager with EXACT methods
-keep class com.elipsetech.elipse.core.CryptoManager {
    public <init>(android.content.Context);
    public java.lang.String computeFileHash(java.io.File);
    public java.lang.String generateFileId();
}

# Keep SecurityConfig constants
-keep class com.elipsetech.elipse.core.SecurityConfig {
    public static final long MAX_FILE_SIZE;
    public static final long FILE_RETENTION_TIME;
    public static final java.lang.String[] ALLOWED_MIME_TYPES;
    public static final java.lang.String[] BLOCKED_EXTENSIONS;
    public static final java.lang.String APP_NAME;
    public static final java.lang.String APP_VERSION;
    public static final boolean ENABLE_DEBUG_LOGGING;
    public static final boolean ENABLE_FILE_PATH_LOGGING;
    public static final boolean ENABLE_URI_LOGGING;
    public static final boolean GDPR_COMPLIANT;
    public static final boolean COPPA_COMPLIANT;
    public static final boolean NO_NETWORK_ACCESS;
}

# Keep MultipleFilePicker with EXACT methods
-keep class com.elipsetech.elipse.media.MultipleFilePicker {
    public <init>(android.content.Context, android.app.Activity);
    public void pickMultipleFiles(java.lang.String, java.lang.String, java.lang.String[], int, long, boolean);
    public void processMultipleFileResult(int, int, android.content.Intent);
    public void cleanup();
}

# Keep MultipleFilePickerFragment with EXACT methods
-keep class com.elipsetech.elipse.media.MultipleFilePickerFragment {
    public <init>();
    public void setMultipleFilePicker(com.elipsetech.elipse.media.MultipleFilePicker);
    public void setPickerIntent(android.content.Intent);
    public void onCreate(android.os.Bundle);
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep GoogleAuthBridgeEnhanced with EXACT methods
-keep class com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced {
    public static com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced getInstance();
    public <init>(android.app.Activity, java.lang.String);
    public void signInWithGoogle(java.lang.String, boolean, boolean, boolean, java.lang.String);
    public void signOut();
    public void silentSignIn(java.lang.String);
    public java.lang.String getAuthCapabilities();
    public boolean isSignedIn();
    public void onActivityResult(int, int, android.content.Intent);
    public void setUnityGameObjectName(java.lang.String);
}

# Keep GoogleAuthBridge (legacy fallback) with EXACT methods
-keep class com.elipsetech.elipse.google.GoogleAuthBridge {
    public static com.elipsetech.elipse.google.GoogleAuthBridge getInstance();
    public <init>(android.app.Activity, java.lang.String);
    public void signInWithGoogle(java.lang.String, boolean, boolean, boolean, java.lang.String);
    public void signOut();
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep MediaProcessor with EXACT methods
-keep class com.elipsetech.elipse.media.MediaProcessor {
    public <init>(android.content.Context);
    public java.lang.String generateImageThumbnail(java.io.File, int);
    public java.lang.String generateVideoThumbnail(java.io.File, int);
    public java.lang.String extractImageMetadata(java.io.File);
    public java.lang.String extractVideoMetadata(java.io.File);
    public java.lang.String extractBasicMetadata(java.io.File);
    public void cleanupThumbnails();
}

#============================================
# Alternative: Using wildcards correctly
#============================================
# If you prefer wildcards, use them like this:
-keepclassmembers class com.elipsetech.elipse.media.MediaServiceBridge {
    public static com.elipsetech.elipse.media.MediaServiceBridge getInstance();
    public void pickDocument(...);
    public void processSelectedFile(...);
    public void cleanup();
}

-keepclassmembers class com.elipsetech.elipse.media.PermissionManager {
    public static void onRequestPermissionsResult(...);
}

#============================================
# Android System Classes
#============================================
# Keep Android Fragment (we use android.app.Fragment, not androidx)
-keep class android.app.Fragment { *; }
-keep class android.app.FragmentManager { *; }
-keep class android.app.FragmentTransaction { *; }

# Keep Parcelable
-keepclassmembers class * implements android.os.Parcelable {
    public static final android.os.Parcelable$Creator CREATOR;
}

# Keep Serializable
-keepclassmembers class * implements java.io.Serializable {
    static final long serialVersionUID;
    private static final java.io.ObjectStreamField[] serialPersistentFields;
    private void writeObject(java.io.ObjectOutputStream);
    private void readObject(java.io.ObjectInputStream);
    java.lang.Object writeReplace();
    java.lang.Object readResolve();
}

#============================================
# AndroidX / Support Library
#============================================
-keep class androidx.** { *; }
-keep interface androidx.** { *; }
-keep class androidx.core.app.ActivityCompat { *; }
-keep class androidx.core.content.ContextCompat { *; }
-keep class androidx.documentfile.provider.DocumentFile { *; }

# AndroidX Credentials (for Google Auth)
-keep class androidx.credentials.** { *; }
-keep interface androidx.credentials.** { *; }
-keep class androidx.credentials.CredentialManager { *; }
-keep class androidx.credentials.GetCredentialRequest { *; }
-keep class androidx.credentials.GetCredentialResponse { *; }
-keep class androidx.credentials.CredentialManagerCallback { *; }
-keep class androidx.credentials.exceptions.** { *; }

# Keep AndroidX annotations
-keepattributes *Annotation*
-keep class androidx.annotation.** { *; }

#============================================
# Google Play Services (for Google Auth fallback)
#============================================
-keep class com.google.android.gms.** { *; }
-keep interface com.google.android.gms.** { *; }
-keep class com.google.android.gms.auth.api.signin.** { *; }
-keep class com.google.android.gms.common.api.** { *; }
-keep class com.google.android.gms.tasks.** { *; }

# Google Identity (for modern Google Auth)
-keep class com.google.android.libraries.identity.googleid.** { *; }
-keep class com.google.android.libraries.identity.googleid.GetGoogleIdOption { *; }
-keep class com.google.android.libraries.identity.googleid.GoogleIdTokenCredential { *; }

# Google Play Services ProGuard warnings suppression
-dontwarn com.google.android.gms.**
-dontwarn com.google.android.libraries.identity.**

#============================================
# JSON Processing
#============================================
# Keep JSON classes (we use org.json in our code)
-keep class org.json.** { *; }
-keepclassmembers class org.json.** { *; }

#============================================
# Reflection & Attributes
#============================================
# Keep attributes for stack traces and reflection
-keepattributes Signature
-keepattributes Exceptions
-keepattributes InnerClasses
-keepattributes EnclosingMethod
-keepattributes *Annotation*
-keepattributes SourceFile,LineNumberTable

#============================================
# Security & Crypto Classes
#============================================
# Keep Java security classes
-keep class java.security.** { *; }
-keep class javax.crypto.** { *; }
-keep class javax.crypto.spec.** { *; }

# Keep Android security classes
-keep class android.security.** { *; }

#============================================
# File Operations
#============================================
# Keep file operation classes
-keep class java.io.File { *; }
-keep class java.io.FileInputStream { *; }
-keep class java.io.FileOutputStream { *; }
-keep class java.io.InputStream { *; }
-keep class java.io.OutputStream { *; }

#============================================
# Android Uri (used in our code)
#============================================
-keep class android.net.Uri { *; }

#============================================
# Logging Removal (Production)
#============================================
# Remove all logging in release builds for security
-assumenosideeffects class android.util.Log {
    public static *** d(...);
    public static *** v(...);
    public static *** i(...);
    public static *** w(...);
    public static *** e(...);
    public static *** wtf(...);
}

#============================================
# Optimization Settings
#============================================
# Optimization passes (0-7)
-optimizationpasses 5

# Don't preverify (Android doesn't need it)
-dontpreverify

# Mixed case class names are allowed
-dontusemixedcaseclassnames

# Don't skip non-public library classes
-dontskipnonpubliclibraryclasses

# Optimize
-optimizations !code/simplification/arithmetic,!code/simplification/cast,!field/*,!class/merging/*

#============================================
# Native Methods
#============================================
# Keep native methods
-keepclasseswithmembernames class * {
    native <methods>;
}

#============================================
# Enum Classes
#============================================
# Keep enums
-keepclassmembers enum * {
    public static **[] values();
    public static ** valueOf(java.lang.String);
}

#============================================
# R class (Resources)
#============================================
# Keep R class and its inner classes
-keep class **.R$* { *; }
-keep class **.R { *; }

#============================================
# Warnings Suppression
#============================================
# Ignore warnings about missing classes (if any)
-dontwarn com.elipsetech.elipse.**
-dontwarn com.unity3d.player.**
-dontwarn org.json.**

# Ignore specific Android warnings
-dontwarn android.app.**
-dontwarn androidx.**

#============================================
# Debugging (Remove in final production)
#============================================
# Keep source file names and line numbers for stack traces
# Comment out these lines for maximum obfuscation in production
-keepattributes SourceFile,LineNumberTable

#============================================
# Final Safety Net (for testing)
#============================================
# Uncomment this if you have issues to keep everything
# -keep class com.elipsetech.elipse.** { *; }