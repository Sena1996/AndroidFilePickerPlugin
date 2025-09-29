# Consumer ProGuard rules for ElipseAndroidFilePickerPlugin
# These rules will be applied to any app that uses this library

# Keep our public API
-keep class com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker {
    public static com.elipseTechnology.sena.devApp.template.utils.filepicker.SecureFilePicker getInstance();
    public void pickFile(java.lang.String, java.lang.String, java.lang.String);
    public void cleanup();
}

# Keep Unity player if the consuming app uses Unity
-keep class com.unity3d.player.** { *; }