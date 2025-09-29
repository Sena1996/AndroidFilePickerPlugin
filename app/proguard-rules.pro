# AndroidFilePickerPlugin ProGuard Rules
# Created by Elipse
# Version 1.0.1 - Fixed method signatures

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
-keep public class com.elipseTechnology.sena.devApp.template.utils.** {
    public *;
    protected *;
}

# Specifically keep our main entry point with EXACT method signatures
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker {
    public static com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker getInstance();
    public void pickFile(java.lang.String, java.lang.String, java.lang.String);
    public void processSelectedFile(android.net.Uri);
    public void cleanup();
}

# Keep PermissionManager with EXACT method signatures
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.PermissionManager {
    public <init>(android.content.Context);
    public void requestPermission(java.lang.String, java.lang.String, com.elipseTechnology.sena.devApp.template.utils.filepicker.PermissionManager$PermissionCallback);
    public static void onRequestPermissionsResult(int, java.lang.String[], int[]);
    public boolean isPermissionPermanentlyDenied(java.lang.String);
    public void openAppSettings();
}

# Keep PermissionCallback interface
-keep interface com.elipseTechnology.sena.devApp.template.utils.filepicker.PermissionManager$PermissionCallback {
    void onResult(boolean);
}

# Keep FilePickerFragment with EXACT methods
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.FilePickerFragment {
    public <init>();
    public void setFilePicker(com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker);
    public void setIntent(android.content.Intent);
    public void onCreate(android.os.Bundle);
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep FileSecurityValidator with EXACT methods
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.FileSecurityValidator {
    public <init>(android.content.Context);
    public boolean validateFile(java.io.File);
    public java.lang.String getMimeType(java.io.File);
}

# Keep CryptoManager with EXACT methods
-keep class com.elipseTechnology.sena.devApp.template.utils.core.CryptoManager {
    public <init>(android.content.Context);
    public java.lang.String computeFileHash(java.io.File);
    public java.lang.String generateFileId();
}

# Keep SecurityConfig constants
-keep class com.elipseTechnology.sena.devApp.template.utils.core.SecurityConfig {
    public static final long MAX_FILE_SIZE;
    public static final long FILE_RETENTION_TIME;
    public static final java.lang.String[] ALLOWED_MIME_TYPES;
    public static final java.lang.String[] BLOCKED_EXTENSIONS;
    public static final java.lang.String APP_NAME;
    public static final java.lang.String APP_VERSION;
}

#============================================
# Alternative: Using wildcards correctly
#============================================
# If you prefer wildcards, use them like this:
-keepclassmembers class com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker {
    public static com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker getInstance();
    public void pickFile(...);
    public void processSelectedFile(...);
    public void cleanup();
}

-keepclassmembers class com.elipseTechnology.sena.devApp.template.utils.filepicker.PermissionManager {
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

# Keep AndroidX annotations
-keepattributes *Annotation*
-keep class androidx.annotation.** { *; }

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
-dontwarn com.elipseTechnology.sena.devApp.template.utils.**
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
# -keep class com.elipseTechnology.sena.devApp.template.utils.** { *; }