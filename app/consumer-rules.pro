# Consumer ProGuard rules for ElipseAndroidFilePickerPlugin
# These rules will be applied to any app that uses this library

# Keep our public API
-keep class com.elipsetech.elipse.media.MediaServiceBridge {
    public static com.elipsetech.elipse.media.MediaServiceBridge getInstance();
    public void pickDocument(java.lang.String, java.lang.String, java.lang.String);
    public void pickDocumentWithOptions(java.lang.String, java.lang.String, java.lang.String, boolean, boolean, int);
    public void pickMultipleDocuments(java.lang.String, java.lang.String, java.lang.String[], int, long, boolean);
    public void capturePhoto(java.lang.String, java.lang.String, java.lang.String, java.lang.String, boolean);
    public void captureVideo(java.lang.String, java.lang.String, java.lang.String, java.lang.String, int, boolean);
    public void cleanup();
}

# Keep Unity player if the consuming app uses Unity
-keep class com.unity3d.player.** { *; }