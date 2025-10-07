using System;
using System.Collections.Generic;
using UnityServiceBridge.Core;

namespace UnityServiceBridge.Services.Media
{
    #region Configuration
    /// <summary>
    /// Configuration for MediaService
    /// </summary>
    [System.Serializable]
    public class MediaConfiguration : ServiceConfiguration
    {
        [UnityEngine.Header("File Picker Settings")]
        public long maxFileSize = 100 * 1024 * 1024; // 100MB
        public bool enableSecurityValidation = true;
        public bool enableHashGeneration = true;
        
        [UnityEngine.Header("Camera Settings")]
        public PhotoQuality defaultPhotoQuality = PhotoQuality.High;
        public VideoQuality defaultVideoQuality = VideoQuality.HD;
        public bool saveToGallery = false;
        
        [UnityEngine.Header("Processing Settings")]
        public bool enableAutoCompression = false;
        public bool enableThumbnailGeneration = true;
    }
    #endregion

    #region Request Models
    [System.Serializable]
    public class DocumentRequest
    {
        public string[] MimeTypes { get; set; } = new[] { "*/*" };
        public long MaxFileSize { get; set; } = 100 * 1024 * 1024; // 100MB
        public string Title { get; set; } = "Select Document";
        public bool AllowMultiple { get; set; } = false;
        public string InitialDirectory { get; set; }
        public bool GenerateThumbnails { get; set; } = true;
        public bool ExtractMetadata { get; set; } = true;
        public ThumbnailSize ThumbnailSize { get; set; } = ThumbnailSize.Medium;
    }

    [System.Serializable]
    public class MultiDocumentRequest : DocumentRequest
    {
        public int MaxFiles { get; set; } = 10;
        public bool AllowMixedTypes { get; set; } = true;
    }

    [System.Serializable]
    public class MediaRequest
    {
        public MediaType[] AllowedTypes { get; set; } = new[] { MediaType.All };
        public long MaxFileSize { get; set; } = 100 * 1024 * 1024;
        public string Title { get; set; } = "Select Media";
        public bool AllowMultiple { get; set; } = false;
    }

    [System.Serializable]
    public class MultiMediaRequest : MediaRequest
    {
        public int MaxFiles { get; set; } = 10;
        public bool AllowMixedTypes { get; set; } = true;
    }

    [System.Serializable]
    public class PhotoCaptureRequest
    {
        public PhotoQuality Quality { get; set; } = PhotoQuality.High;
        public CameraFacing CameraFacing { get; set; } = CameraFacing.Back;
        public bool SaveToGallery { get; set; } = false;
        public string OutputDirectory { get; set; }
    }

    [System.Serializable]
    public class VideoCaptureRequest
    {
        public VideoQuality Quality { get; set; } = VideoQuality.HD;
        public int MaxDurationSeconds { get; set; } = 300; // 5 minutes
        public CameraFacing CameraFacing { get; set; } = CameraFacing.Back;
        public bool SaveToGallery { get; set; } = false;
    }

    [System.Serializable]
    public class DocumentScanRequest
    {
        public ScanQuality Quality { get; set; } = ScanQuality.High;
        public bool AutoCrop { get; set; } = true;
        public bool EnhanceColors { get; set; } = true;
        public string OutputFormat { get; set; } = "PDF";
    }

    [System.Serializable]
    public class CompressionRequest
    {
        public string FilePath { get; set; }
        public CompressionLevel Level { get; set; } = CompressionLevel.Medium;
        public long TargetSize { get; set; } = 0; // 0 = auto
        public string OutputPath { get; set; }
    }

    [System.Serializable]
    public class ConversionRequest
    {
        public string FilePath { get; set; }
        public string TargetFormat { get; set; }
        public string OutputPath { get; set; }
        public Dictionary<string, object> Options { get; set; } = new Dictionary<string, object>();
    }

    [System.Serializable]
    public class ThumbnailRequest
    {
        public string FilePath { get; set; }
        public int Width { get; set; } = 150;
        public int Height { get; set; } = 150;
        public string OutputPath { get; set; }
        public ThumbnailFormat Format { get; set; } = ThumbnailFormat.JPEG;
    }
    #endregion

    #region Response Models
    [System.Serializable]
    public class MediaResult
    {
        public bool Success { get; set; }
        public string MediaId { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public long Size { get; set; }
        public string MimeType { get; set; }
        public string Hash { get; set; }
        public MediaMetadata Metadata { get; set; }
        public string ThumbnailPath { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime Timestamp { get; set; }
    }

    [System.Serializable]
    public class MediaMetadata
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public TimeSpan Duration { get; set; }
        public string Format { get; set; }
        public long BitRate { get; set; }
        public DateTime DateTaken { get; set; }
        public string CameraModel { get; set; }
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }
        public int Orientation { get; set; }
        public bool HasThumbnail { get; set; }
        public Dictionary<string, string> ExifData { get; set; } = new Dictionary<string, string>();
        public string[] Tags { get; set; } = new string[0];
    }

    [System.Serializable]
    public class MediaServiceHealth
    {
        public bool IsHealthy { get; set; }
        public string Version { get; set; }
        public DateTime LastActivity { get; set; }
        public string[] AvailableOperations { get; set; }
    }

    [System.Serializable]
    public class MediaProgress
    {
        public int CurrentFile { get; set; }
        public int TotalFiles { get; set; }
        public float Progress { get; set; } // 0.0 to 1.0
        public string CurrentOperation { get; set; }
        public string CurrentFileName { get; set; }
    }
    #endregion

    #region Enums
    public enum MediaType
    {
        All,
        Document,
        Image,
        Video,
        Audio
    }

    public enum PhotoQuality
    {
        Low,
        Medium,
        High,
        Original
    }

    public enum VideoQuality
    {
        Low,
        SD,
        HD,
        FullHD,
        UHD
    }

    public enum ScanQuality
    {
        Low,
        Medium,
        High,
        Ultra
    }

    public enum CameraFacing
    {
        Front,
        Back
    }

    public enum CompressionLevel
    {
        Low,
        Medium,
        High,
        Maximum
    }

    public enum ThumbnailFormat
    {
        JPEG,
        PNG,
        WebP
    }

    public enum ThumbnailSize
    {
        Small = 128,
        Medium = 256,
        Large = 512,
        XLarge = 1024
    }
    #endregion
}