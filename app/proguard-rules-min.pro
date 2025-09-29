# Minimal ProGuard Rules for AndroidFilePickerPlugin.min.app
# Maximum compression and obfuscation for Unity integration

#============================================
# Unity Integration (ESSENTIAL - DO NOT REMOVE)
#============================================
-keep class com.unity3d.player.** { *; }

#============================================
# Core Plugin Classes (Unity Entry Points)
#============================================
# Only keep the essential public methods that Unity calls
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker {
    public static com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker getInstance();
    public void pickFile(java.lang.String, java.lang.String, java.lang.String);
    public void cleanup();
}

# Keep only essential permission methods
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.PermissionManager {
    public static void onRequestPermissionsResult(int, java.lang.String[], int[]);
}

#============================================
# Android System (Minimal)
#============================================
-keep class android.app.Fragment { 
    public void onCreate(android.os.Bundle);
    public void onActivityResult(int, int, android.content.Intent);
}

# Keep essential Uri methods
-keep class android.net.Uri {
    public static android.net.Uri parse(java.lang.String);
    public java.lang.String toString();
}

#============================================
# JSON (Essential for Unity communication)
#============================================
-keep class org.json.JSONObject {
    public <init>();
    public <init>(java.lang.String);
    public org.json.JSONObject put(java.lang.String, java.lang.Object);
    public java.lang.String toString();
}

#============================================
# Security (Minimal)
#============================================
-keep class java.security.MessageDigest {
    public static java.security.MessageDigest getInstance(java.lang.String);
    public byte[] digest(byte[]);
}

#============================================
# Remove ALL Logging
#============================================
-assumenosideeffects class android.util.Log {
    public static *** d(...);
    public static *** v(...);
    public static *** i(...);
    public static *** w(...);
    public static *** e(...);
    public static *** wtf(...);
}

# Remove our debug logging
-assumenosideeffects class com.elipseTechnology.sena.devApp.template.utils.** {
    *** log*(...);
    *** debug*(...);
}

#============================================
# Maximum Optimization
#============================================
-optimizationpasses 7
-allowaccessmodification
-dontpreverify
-dontusemixedcaseclassnames
-dontskipnonpubliclibraryclasses

# Aggressive optimizations
-optimizations !code/simplification/arithmetic,!code/simplification/cast,!field/*,!class/merging/*,!code/allocation/variable

# Remove unused methods aggressively
-assumenosideeffects class java.lang.String {
    public java.lang.String intern();
}

#============================================
# Obfuscation Settings
#============================================
# Use aggressive name obfuscation
-repackageclasses 'a'

# Remove debug attributes (smaller file size)
-keepattributes Exceptions
-keepattributes InnerClasses
-keepattributes Signature

# Remove source file names and line numbers for maximum compression
# -keepattributes SourceFile,LineNumberTable  # REMOVED for minimal size

#============================================
# Remove Unused Code
#============================================
# Remove reflection
-assumenosideeffects class java.lang.Class {
    public java.lang.reflect.Method[] getMethods();
    public java.lang.reflect.Method getMethod(java.lang.String, java.lang.Class[]);
    *** getField*(...);
    *** getDeclared*(...);
}

# Remove unused AndroidX components
-dontwarn androidx.**
-dontwarn com.google.android.material.**

#============================================
# Warnings Suppression  
#============================================
-dontwarn com.elipseTechnology.sena.devApp.template.utils.**
-dontwarn com.unity3d.player.**
-dontwarn org.json.**
-dontwarn android.**
-dontwarn java.**
-dontwarn javax.**

#============================================
# Final Safety (Essential Unity Methods)
#============================================
# Ensure Unity can still call our methods
-keepclassmembers class com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker {
    public void processSelectedFile(android.net.Uri);
}

# Keep native method calls
-keepclasseswithmembernames class * {
    native <methods>;
}

# Keep enums minimal
-keepclassmembers enum * {
    public static **[] values();
    public static ** valueOf(java.lang.String);
}