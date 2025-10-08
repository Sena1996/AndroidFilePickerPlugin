# Changelog
All notable changes to Unity Service Bridge will be documented in this file.

## [1.0.0] - 2025-10-08

### Added
- **File Picker Service**: Single and multiple file selection with security validation
- **Google Authentication Service**: Native account picker with Credential Manager API
- **AWS Cognito Integration**: Ready-to-use Cognito federation support
- **Security Features**: 
  - SecureLogger with production-safe logging
  - File validation with magic byte checking
  - Automatic temporary file cleanup
  - Privacy-compliant data handling
- **Unity Integration**: 
  - Modular service architecture
  - Complete C# wrapper classes
  - Comprehensive example scripts
- **Store Compliance**: 
  - Google Play Store policy compliant
  - iOS App Store compatible
  - GDPR and COPPA compliant
  - No internet permissions required

### Security
- All sensitive data logging removed from production builds
- Secure token handling with no credential exposure
- Production-grade error handling and recovery

### Compatibility
- Android 6.0+ (API 23+)
- Unity 2019.4+
- Target SDK 34 (Android 14)
- Graceful iOS error handling

### Documentation
- Complete API documentation
- Integration examples
- Store submission guidelines
- Privacy policy templates