package com.elipsetech.elipse.core;
import com.elipsetech.elipse.core.SecureLogger;

import android.content.Context;
import android.util.Base64;
import android.util.Log;

import java.io.File;
import java.io.FileInputStream;
import java.security.MessageDigest;

/**
 * Handles encryption and hashing
 * Created by Elipse
 */
public class CryptoManager {

    private static final String TAG = "ElipseCrypto";

    private Context context;

    public CryptoManager(Context context) {
        this.context = context;
    }

    /**
     * Compute SHA-256 hash of file
     */
    public String computeFileHash(File file) {
        try {
            MessageDigest md = MessageDigest.getInstance("SHA-256");

            try (FileInputStream fis = new FileInputStream(file)) {
                byte[] buffer = new byte[8192];
                int bytesRead;

                while ((bytesRead = fis.read(buffer)) != -1) {
                    md.update(buffer, 0, bytesRead);
                }
            }

            byte[] digest = md.digest();

            // Convert to hex string
            StringBuilder hexString = new StringBuilder();
            for (byte b : digest) {
                String hex = Integer.toHexString(0xff & b);
                if (hex.length() == 1) {
                    hexString.append('0');
                }
                hexString.append(hex);
            }

            return hexString.toString();

        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to compute hash: " + e.getMessage());
            return "";
        }
    }

    /**
     * Generate random file ID
     */
    public String generateFileId() {
        try {
            MessageDigest md = MessageDigest.getInstance("SHA-1");
            md.update(String.valueOf(System.currentTimeMillis()).getBytes());
            md.update(String.valueOf(Math.random()).getBytes());

            byte[] digest = md.digest();
            return Base64.encodeToString(digest, Base64.URL_SAFE | Base64.NO_WRAP);

        } catch (Exception e) {
            SecureLogger.e(TAG, "Failed to generate ID: " + e.getMessage());
            return String.valueOf(System.currentTimeMillis());
        }
    }
}