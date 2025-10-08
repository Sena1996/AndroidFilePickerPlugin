using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple example showing how to use AndroidFilePicker
/// Just attach this to any GameObject with UI buttons
/// </summary>
public class SimpleExample : MonoBehaviour
{
    [Header("UI Elements (Optional)")]
    public Button pickImageButton;
    public Button pickFileButton;
    public Button googleSignInButton;
    public Text statusText;
    
    [Header("Google Configuration")]
    public string googleClientId = "your-client-id.apps.googleusercontent.com";
    
    void Start()
    {
        // Subscribe to file picker events
        AndroidFilePicker.OnFileSelected += OnFileSelected;
        AndroidFilePicker.OnGoogleAuth += OnGoogleAuth;
        
        // Setup UI buttons if available
        if (pickImageButton != null)
            pickImageButton.onClick.AddListener(() => AndroidFilePicker.PickImage());
            
        if (pickFileButton != null)
            pickFileButton.onClick.AddListener(() => AndroidFilePicker.PickFile());
            
        if (googleSignInButton != null)
            googleSignInButton.onClick.AddListener(() => AndroidFilePicker.SignInWithGoogle(googleClientId));
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        AndroidFilePicker.OnFileSelected -= OnFileSelected;
        AndroidFilePicker.OnGoogleAuth -= OnGoogleAuth;
    }
    
    #region UI Button Methods (Call these from UI or code)
    
    public void PickImage()
    {
        UpdateStatus("Picking image...");
        AndroidFilePicker.PickImage();
    }
    
    public void PickVideo()
    {
        UpdateStatus("Picking video...");
        AndroidFilePicker.PickVideo();
    }
    
    public void PickFile()
    {
        UpdateStatus("Picking file...");
        AndroidFilePicker.PickFile();
    }
    
    public void PickDocument()
    {
        UpdateStatus("Picking document...");
        AndroidFilePicker.PickDocument();
    }
    
    public void SignInWithGoogle()
    {
        if (string.IsNullOrEmpty(googleClientId) || googleClientId.Contains("your-client-id"))
        {
            UpdateStatus("Please set your Google Client ID first!");
            return;
        }
        
        UpdateStatus("Signing in with Google...");
        AndroidFilePicker.SignInWithGoogle(googleClientId);
    }
    
    public void SignOutGoogle()
    {
        UpdateStatus("Signing out...");
        AndroidFilePicker.SignOutGoogle();
    }
    
    #endregion
    
    #region Event Handlers
    
    private void OnFileSelected(FileResult result)
    {
        if (result.success)
        {
            UpdateStatus($"✅ File selected: {result.name} ({result.size} bytes)");
            Debug.Log($"File path: {result.path}");
            Debug.Log($"File hash: {result.hash}");
            
            // Use the selected file here
            ProcessSelectedFile(result);
        }
        else
        {
            UpdateStatus($"❌ File selection failed: {result.errorMessage}");
            Debug.LogError($"Error: {result.errorCode} - {result.errorMessage}");
        }
    }
    
    private void OnGoogleAuth(AuthResult result)
    {
        if (result.success)
        {
            UpdateStatus($"✅ Signed in as: {result.email}");
            Debug.Log($"Google ID Token: {result.idToken}");
            
            // Use the authentication result here
            ProcessGoogleAuth(result);
        }
        else
        {
            UpdateStatus($"❌ Google sign in failed: {result.errorMessage}");
            Debug.LogError($"Error: {result.errorCode} - {result.errorMessage}");
        }
    }
    
    #endregion
    
    #region Your Custom Logic
    
    private void ProcessSelectedFile(FileResult file)
    {
        // Add your file processing logic here
        Debug.Log($"Processing file: {file.name}");
        
        // Example: Load image if it's an image file
        if (file.name.ToLower().EndsWith(".jpg") || file.name.ToLower().EndsWith(".png"))
        {
            // Load and display image
            LoadImageFile(file.path);
        }
    }
    
    private void ProcessGoogleAuth(AuthResult auth)
    {
        // Add your authentication logic here
        Debug.Log($"User authenticated: {auth.email}");
        
        // Example: Send ID token to your server
        // SendTokenToServer(auth.idToken);
    }
    
    private void LoadImageFile(string filePath)
    {
        // Example image loading code
        Debug.Log($"Loading image from: {filePath}");
        // Implement your image loading logic here
    }
    
    #endregion
    
    #region Helper Methods
    
    private void UpdateStatus(string message)
    {
        Debug.Log(message);
        if (statusText != null)
            statusText.text = message;
    }
    
    #endregion
}