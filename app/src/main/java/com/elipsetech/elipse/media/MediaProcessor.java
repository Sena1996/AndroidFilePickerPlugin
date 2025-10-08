package com.elipsetech.elipse.media;
import com.elipsetech.elipse.core.SecureLogger;

import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.graphics.Matrix;
import android.media.ExifInterface;
import android.media.MediaMetadataRetriever;
import android.net.Uri;
import android.util.Log;

import org.json.JSONObject;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Locale;
import java.util.UUID;

/**
 * MediaProcessor - Handles thumbnail generation and metadata extraction
 * Part of UnityServiceBridge architecture
 */
public class MediaProcessor {

    private static final String TAG = "MediaProcessor";
    private Context context;

    public MediaProcessor(Context context) {
        this.context = context;
    }

    /**
     * Generate thumbnail for image file
     */
    public String generateImageThumbnail(File imageFile, int thumbnailSize) {
        try {
            // Decode image bounds first
            BitmapFactory.Options options = new BitmapFactory.Options();
            options.inJustDecodeBounds = true;
            BitmapFactory.decodeFile(imageFile.getAbsolutePath(), options);

            // Calculate sample size
            int sampleSize = calculateSampleSize(options.outWidth, options.outHeight, thumbnailSize);
            
            // Decode with sample size
            options.inJustDecodeBounds = false;
            options.inSampleSize = sampleSize;
            Bitmap bitmap = BitmapFactory.decodeFile(imageFile.getAbsolutePath(), options);

            if (bitmap == null) {
                SecureLogger.e(TAG, "Failed to decode image for thumbnail");
                return null;
            }

            // Handle image orientation
            bitmap = handleImageOrientation(bitmap, imageFile);

            // Scale to exact thumbnail size
            bitmap = scaleBitmapToSize(bitmap, thumbnailSize);

            // Save thumbnail
            return saveThumbnail(bitmap, "thumb_image_");

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error generating image thumbnail: " + e.getMessage());
            return null;
        }
    }

    /**
     * Generate thumbnail for video file
     */
    public String generateVideoThumbnail(File videoFile, int thumbnailSize) {
        try {
            MediaMetadataRetriever retriever = new MediaMetadataRetriever();
            retriever.setDataSource(videoFile.getAbsolutePath());

            // Get frame at 1 second
            Bitmap bitmap = retriever.getFrameAtTime(1000000); // 1 second in microseconds
            retriever.release();

            if (bitmap == null) {
                SecureLogger.e(TAG, "Failed to extract video frame for thumbnail");
                return null;
            }

            // Scale to thumbnail size
            bitmap = scaleBitmapToSize(bitmap, thumbnailSize);

            // Save thumbnail
            return saveThumbnail(bitmap, "thumb_video_");

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error generating video thumbnail: " + e.getMessage());
            return null;
        }
    }

    /**
     * Extract metadata from image file
     */
    public String extractImageMetadata(File imageFile) {
        try {
            JSONObject metadata = new JSONObject();

            // Basic file info
            BitmapFactory.Options options = new BitmapFactory.Options();
            options.inJustDecodeBounds = true;
            BitmapFactory.decodeFile(imageFile.getAbsolutePath(), options);

            metadata.put("width", options.outWidth);
            metadata.put("height", options.outHeight);
            metadata.put("format", options.outMimeType);

            // EXIF data
            try {
                ExifInterface exif = new ExifInterface(imageFile.getAbsolutePath());
                
                // Camera info
                String cameraMake = exif.getAttribute(ExifInterface.TAG_MAKE);
                String cameraModel = exif.getAttribute(ExifInterface.TAG_MODEL);
                if (cameraMake != null && cameraModel != null) {
                    metadata.put("cameraModel", cameraMake + " " + cameraModel);
                }

                // Date taken
                String dateTimeString = exif.getAttribute(ExifInterface.TAG_DATETIME);
                if (dateTimeString != null) {
                    try {
                        SimpleDateFormat format = new SimpleDateFormat("yyyy:MM:dd HH:mm:ss", Locale.US);
                        Date date = format.parse(dateTimeString);
                        metadata.put("dateTaken", date.getTime());
                    } catch (Exception e) {
                        SecureLogger.w(TAG, "Failed to parse EXIF date: " + e.getMessage());
                    }
                }

                // GPS coordinates
                float[] latLong = new float[2];
                if (exif.getLatLong(latLong)) {
                    metadata.put("latitude", latLong[0]);
                    metadata.put("longitude", latLong[1]);
                }

                // Orientation
                int orientation = exif.getAttributeInt(ExifInterface.TAG_ORIENTATION, ExifInterface.ORIENTATION_NORMAL);
                metadata.put("orientation", orientation);

                // Additional EXIF data
                JSONObject exifData = new JSONObject();
                addExifAttribute(exifData, exif, "ISO", ExifInterface.TAG_ISO_SPEED_RATINGS);
                addExifAttribute(exifData, exif, "FNumber", ExifInterface.TAG_F_NUMBER);
                addExifAttribute(exifData, exif, "ExposureTime", ExifInterface.TAG_EXPOSURE_TIME);
                addExifAttribute(exifData, exif, "FocalLength", ExifInterface.TAG_FOCAL_LENGTH);
                
                metadata.put("exifData", exifData);

            } catch (IOException e) {
                SecureLogger.w(TAG, "Failed to read EXIF data: " + e.getMessage());
            }

            metadata.put("hasThumbnail", true);
            return metadata.toString();

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error extracting image metadata: " + e.getMessage());
            return "{}";
        }
    }

    /**
     * Extract metadata from video file
     */
    public String extractVideoMetadata(File videoFile) {
        try {
            JSONObject metadata = new JSONObject();
            MediaMetadataRetriever retriever = new MediaMetadataRetriever();
            
            try {
                retriever.setDataSource(videoFile.getAbsolutePath());

                // Video dimensions
                String width = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_VIDEO_WIDTH);
                String height = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_VIDEO_HEIGHT);
                if (width != null) metadata.put("width", Integer.parseInt(width));
                if (height != null) metadata.put("height", Integer.parseInt(height));

                // Duration
                String duration = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_DURATION);
                if (duration != null) {
                    metadata.put("duration", Long.parseLong(duration));
                }

                // Bitrate
                String bitrate = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_BITRATE);
                if (bitrate != null) {
                    metadata.put("bitRate", Long.parseLong(bitrate));
                }

                // Format
                String mimeType = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_MIMETYPE);
                if (mimeType != null) {
                    metadata.put("format", mimeType);
                }

                // Date
                String date = retriever.extractMetadata(MediaMetadataRetriever.METADATA_KEY_DATE);
                if (date != null) {
                    try {
                        metadata.put("dateTaken", Long.parseLong(date));
                    } catch (NumberFormatException e) {
                        SecureLogger.w(TAG, "Invalid date format in video metadata");
                    }
                }

                metadata.put("hasThumbnail", true);

            } finally {
                retriever.release();
            }

            return metadata.toString();

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error extracting video metadata: " + e.getMessage());
            return "{}";
        }
    }

    /**
     * Extract basic metadata for other file types
     */
    public String extractBasicMetadata(File file) {
        try {
            JSONObject metadata = new JSONObject();
            metadata.put("format", getMimeType(file));
            metadata.put("hasThumbnail", false);
            return metadata.toString();
        } catch (Exception e) {
            SecureLogger.e(TAG, "Error extracting basic metadata: " + e.getMessage());
            return "{}";
        }
    }

    // Private helper methods

    private int calculateSampleSize(int width, int height, int targetSize) {
        int sampleSize = 1;
        while (width / sampleSize > targetSize || height / sampleSize > targetSize) {
            sampleSize *= 2;
        }
        return sampleSize;
    }

    private Bitmap handleImageOrientation(Bitmap bitmap, File imageFile) {
        try {
            ExifInterface exif = new ExifInterface(imageFile.getAbsolutePath());
            int orientation = exif.getAttributeInt(ExifInterface.TAG_ORIENTATION, ExifInterface.ORIENTATION_NORMAL);

            Matrix matrix = new Matrix();
            switch (orientation) {
                case ExifInterface.ORIENTATION_ROTATE_90:
                    matrix.postRotate(90);
                    break;
                case ExifInterface.ORIENTATION_ROTATE_180:
                    matrix.postRotate(180);
                    break;
                case ExifInterface.ORIENTATION_ROTATE_270:
                    matrix.postRotate(270);
                    break;
                default:
                    return bitmap; // No rotation needed
            }

            return Bitmap.createBitmap(bitmap, 0, 0, bitmap.getWidth(), bitmap.getHeight(), matrix, true);

        } catch (Exception e) {
            SecureLogger.w(TAG, "Failed to handle image orientation: " + e.getMessage());
            return bitmap;
        }
    }

    private Bitmap scaleBitmapToSize(Bitmap bitmap, int targetSize) {
        int width = bitmap.getWidth();
        int height = bitmap.getHeight();
        
        float scale = Math.min((float) targetSize / width, (float) targetSize / height);
        
        int newWidth = Math.round(width * scale);
        int newHeight = Math.round(height * scale);
        
        return Bitmap.createScaledBitmap(bitmap, newWidth, newHeight, true);
    }

    private String saveThumbnail(Bitmap bitmap, String prefix) {
        try {
            // Create thumbnails directory
            File thumbDir = new File(context.getFilesDir(), "thumbnails");
            if (!thumbDir.exists()) {
                thumbDir.mkdirs();
            }

            // Generate unique filename
            String fileName = prefix + System.currentTimeMillis() + "_" + 
                            UUID.randomUUID().toString().substring(0, 8) + ".jpg";
            File thumbFile = new File(thumbDir, fileName);

            // Save thumbnail
            FileOutputStream out = new FileOutputStream(thumbFile);
            bitmap.compress(Bitmap.CompressFormat.JPEG, 85, out);
            out.flush();
            out.close();

            SecureLogger.d(TAG, "Thumbnail saved successfully (Size: " + thumbFile.length() + " bytes)");
            return thumbFile.getAbsolutePath();

        } catch (Exception e) {
            SecureLogger.e(TAG, "Error saving thumbnail: " + e.getMessage());
            return null;
        }
    }

    private void addExifAttribute(JSONObject exifData, ExifInterface exif, String key, String tag) {
        try {
            String value = exif.getAttribute(tag);
            if (value != null && !value.isEmpty()) {
                exifData.put(key, value);
            }
        } catch (Exception e) {
            SecureLogger.w(TAG, "Failed to add EXIF attribute " + key + ": " + e.getMessage());
        }
    }

    private String getMimeType(File file) {
        String name = file.getName().toLowerCase();
        if (name.endsWith(".jpg") || name.endsWith(".jpeg")) return "image/jpeg";
        if (name.endsWith(".png")) return "image/png";
        if (name.endsWith(".gif")) return "image/gif";
        if (name.endsWith(".webp")) return "image/webp";
        if (name.endsWith(".mp4")) return "video/mp4";
        if (name.endsWith(".avi")) return "video/avi";
        if (name.endsWith(".mov")) return "video/quicktime";
        if (name.endsWith(".mp3")) return "audio/mpeg";
        if (name.endsWith(".wav")) return "audio/wav";
        if (name.endsWith(".pdf")) return "application/pdf";
        return "application/octet-stream";
    }

    /**
     * Cleanup old thumbnails
     */
    public void cleanupThumbnails() {
        try {
            File thumbDir = new File(context.getFilesDir(), "thumbnails");
            if (thumbDir.exists()) {
                File[] files = thumbDir.listFiles();
                if (files != null) {
                    long currentTime = System.currentTimeMillis();
                    int deletedCount = 0;
                    
                    for (File file : files) {
                        // Delete thumbnails older than 1 hour
                        if (currentTime - file.lastModified() > 3600000) { // 1 hour
                            if (file.delete()) {
                                deletedCount++;
                            }
                        }
                    }
                    
                    SecureLogger.d(TAG, "Deleted " + deletedCount + " old thumbnails");
                }
            }
        } catch (Exception e) {
            SecureLogger.e(TAG, "Thumbnail cleanup failed: " + e.getMessage());
        }
    }
}