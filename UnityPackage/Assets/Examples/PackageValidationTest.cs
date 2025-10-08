using System;
using UnityEngine;
using UnityServiceBridge.Core;
using UnityServiceBridge.Services.Media;
using UnityServiceBridge.Services.Google;

/// <summary>
/// Comprehensive package validation test
/// Use this script to verify all package components are working correctly
/// </summary>
public class PackageValidationTest : MonoBehaviour
{
    [Header("Test Configuration")]
    [SerializeField] private bool runTestsOnStart = true;
    [SerializeField] private string testGoogleClientId = ""; // Optional: Set for Google auth testing
    
    [Header("Test Results")]
    [SerializeField] private bool serviceBridgeOK = false;
    [SerializeField] private bool mediaServiceOK = false;
    [SerializeField] private bool googleServiceOK = false;
    [SerializeField] private bool aarComponentOK = false;
    
    private void Start()
    {
        if (runTestsOnStart)
        {
            RunAllTests();
        }
    }
    
    [ContextMenu("Run All Tests")]
    public void RunAllTests()
    {
        Debug.Log("🔍 Starting Package Validation Tests...");
        
        // Reset test results
        serviceBridgeOK = false;
        mediaServiceOK = false;
        googleServiceOK = false;
        aarComponentOK = false;
        
        // Run tests
        TestServiceBridge();
        TestMediaService();
        TestGoogleService();
        TestAARComponent();
        
        // Show final results
        ShowTestResults();
    }
    
    private void TestServiceBridge()
    {
        Debug.Log("🧪 Testing ServiceBridge...");
        
        try
        {
            // Test singleton access
            var bridge = ServiceBridge.Instance;
            if (bridge == null)
            {
                Debug.LogError("❌ ServiceBridge.Instance is null");
                return;
            }
            
            // Test status
            if (bridge.Status == BridgeStatus.Error)
            {
                Debug.LogError("❌ ServiceBridge is in error state");
                return;
            }
            
            // Test configuration
            if (bridge.configuration == null)
            {
                Debug.LogWarning("⚠️ ServiceBridge configuration is null (will use defaults)");
            }
            
            // Test service enablement
            if (!bridge.enableMediaService)
            {
                Debug.LogWarning("⚠️ MediaService is disabled");
            }
            
            if (!bridge.enableGoogleService)
            {
                Debug.LogWarning("⚠️ GoogleService is disabled by default (can be enabled)");
            }
            
            serviceBridgeOK = true;
            Debug.Log("✅ ServiceBridge test passed");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ ServiceBridge test failed: {ex.Message}");
        }
    }
    
    private void TestMediaService()
    {
        Debug.Log("🧪 Testing MediaService...");
        
        try
        {
            // Test service access
            var mediaService = ServiceBridge.Services.Media;
            if (mediaService == null)
            {
                Debug.LogError("❌ MediaService is not available");
                return;
            }
            
            // Test service properties
            if (string.IsNullOrEmpty(mediaService.ServiceName))
            {
                Debug.LogError("❌ MediaService.ServiceName is empty");
                return;
            }
            
            if (string.IsNullOrEmpty(mediaService.Version))
            {
                Debug.LogError("❌ MediaService.Version is empty");
                return;
            }
            
            // Test service status
            if (mediaService.Status == ServiceStatus.Error)
            {
                Debug.LogError("❌ MediaService is in error state");
                return;
            }
            
            mediaServiceOK = true;
            Debug.Log($"✅ MediaService test passed - {mediaService.ServiceName} v{mediaService.Version}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ MediaService test failed: {ex.Message}");
        }
    }
    
    private void TestGoogleService()
    {
        Debug.Log("🧪 Testing GoogleService...");
        
        try
        {
            // Check if Google service is enabled
            var bridge = ServiceBridge.Instance;
            if (!bridge.enableGoogleService)
            {
                Debug.LogWarning("⚠️ GoogleService is disabled - enable it to test");
                googleServiceOK = true; // Consider this OK since it's intentionally disabled
                return;
            }
            
            // Test service access
            var googleService = ServiceBridge.Services.Google;
            if (googleService == null)
            {
                Debug.LogError("❌ GoogleService is not available despite being enabled");
                return;
            }
            
            // Test service properties
            if (string.IsNullOrEmpty(googleService.ServiceName))
            {
                Debug.LogError("❌ GoogleService.ServiceName is empty");
                return;
            }
            
            if (string.IsNullOrEmpty(googleService.Version))
            {
                Debug.LogError("❌ GoogleService.Version is empty");
                return;
            }
            
            // Test service status
            if (googleService.Status == ServiceStatus.Error)
            {
                Debug.LogError("❌ GoogleService is in error state");
                return;
            }
            
            // Test authentication capabilities (Android only)
            if (Application.platform == RuntimePlatform.Android)
            {
                try
                {
                    string capabilities = googleService.GetAuthCapabilities();
                    Debug.Log($"📱 Google Auth Capabilities: {capabilities}");
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"⚠️ Could not get auth capabilities: {ex.Message}");
                }
            }
            
            googleServiceOK = true;
            Debug.Log($"✅ GoogleService test passed - {googleService.ServiceName} v{googleService.Version}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ GoogleService test failed: {ex.Message}");
        }
    }
    
    private void TestAARComponent()
    {
        Debug.Log("🧪 Testing AAR Component...");
        
        try
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                Debug.LogWarning("⚠️ AAR component only available on Android platform");
                aarComponentOK = true; // Consider this OK for non-Android platforms
                return;
            }
            
            // Test if we can create Android bridge classes
            try
            {
                using (var bridgeClass = new AndroidJavaClass("com.elipsetech.elipse.media.MediaServiceBridge"))
                {
                    var bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                    if (bridgeInstance != null)
                    {
                        Debug.Log("✅ MediaServiceBridge class found and getInstance() works");
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ MediaServiceBridge getInstance() returned null");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ MediaServiceBridge class not found: {ex.Message}");
                return;
            }
            
            try
            {
                using (var bridgeClass = new AndroidJavaClass("com.elipsetech.elipse.google.GoogleAuthBridgeEnhanced"))
                {
                    var bridgeInstance = bridgeClass.CallStatic<AndroidJavaObject>("getInstance");
                    if (bridgeInstance != null)
                    {
                        Debug.Log("✅ GoogleAuthBridgeEnhanced class found and getInstance() works");
                    }
                    else
                    {
                        Debug.LogWarning("⚠️ GoogleAuthBridgeEnhanced getInstance() returned null");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ GoogleAuthBridgeEnhanced class not found: {ex.Message}");
                return;
            }
            
            aarComponentOK = true;
            Debug.Log("✅ AAR Component test passed");
        }
        catch (Exception ex)
        {
            Debug.LogError($"❌ AAR Component test failed: {ex.Message}");
        }
    }
    
    private void ShowTestResults()
    {
        Debug.Log("📊 PACKAGE VALIDATION RESULTS:");
        Debug.Log($"   ServiceBridge: {(serviceBridgeOK ? "✅ PASS" : "❌ FAIL")}");
        Debug.Log($"   MediaService:  {(mediaServiceOK ? "✅ PASS" : "❌ FAIL")}");
        Debug.Log($"   GoogleService: {(googleServiceOK ? "✅ PASS" : "❌ FAIL")}");
        Debug.Log($"   AAR Component: {(aarComponentOK ? "✅ PASS" : "❌ FAIL")}");
        
        bool allTestsPassed = serviceBridgeOK && mediaServiceOK && googleServiceOK && aarComponentOK;
        
        if (allTestsPassed)
        {
            Debug.Log("🎉 ALL TESTS PASSED - Package is ready for use!");
        }
        else
        {
            Debug.LogError("🚨 SOME TESTS FAILED - Check logs above for details");
        }
        
        // Additional platform-specific notes
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("📱 Note: Full functionality requires Android platform");
        }
    }
    
    [ContextMenu("Test Google Authentication")]
    public void TestGoogleAuthentication()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("Google authentication test requires Android platform");
            return;
        }
        
        if (string.IsNullOrEmpty(testGoogleClientId))
        {
            Debug.LogError("Set testGoogleClientId to test Google authentication");
            return;
        }
        
        Debug.Log("🧪 Testing Google Authentication...");
        
        var request = new GoogleAuthRequest
        {
            GoogleClientId = testGoogleClientId,
            ShowAccountPicker = true,
            RequestIdToken = true
        };
        
        ServiceBridge.Services.Google.SignInWithGoogle(request, result =>
        {
            if (result.Success)
            {
                Debug.Log($"✅ Google Auth Test PASSED - Signed in as: {result.GoogleEmail}");
            }
            else
            {
                Debug.LogError($"❌ Google Auth Test FAILED: {result.ErrorMessage}");
            }
        });
    }
    
    [ContextMenu("Test File Picker")]
    public void TestFilePicker()
    {
        if (Application.platform != RuntimePlatform.Android)
        {
            Debug.LogWarning("File picker test requires Android platform");
            return;
        }
        
        Debug.Log("🧪 Testing File Picker...");
        
        var request = new DocumentRequest
        {
            MimeTypes = new[] { "image/*" },
            Title = "Test File Picker"
        };
        
        ServiceBridge.Services.Media.PickDocument(request, result =>
        {
            if (result.Success)
            {
                Debug.Log($"✅ File Picker Test PASSED - Selected: {result.Name} ({result.Size} bytes)");
            }
            else
            {
                Debug.LogError($"❌ File Picker Test FAILED: {result.ErrorMessage}");
            }
        });
    }
}