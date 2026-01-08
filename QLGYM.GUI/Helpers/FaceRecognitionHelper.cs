using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace QLGYM.GUI.Helpers
{
    /// <summary>
    /// Advanced Face Recognition Helper with LockBits optimization and caching
    /// No external dependencies required
    /// </summary>
    public static class FaceRecognitionHelper
    {
        #region Recognition Cache

        // Cache: MemberId -> (LastMatchTime, WasSuccessful)
        private static readonly Dictionary<int, (DateTime Time, bool Success)> _recognitionCache 
            = new Dictionary<int, (DateTime, bool)>();
        
        private const int CACHE_DURATION_SECONDS = 5;

        /// <summary>
        /// Check if this member was recently recognized (avoid spam)
        /// </summary>
        public static bool IsRecentlyRecognized(int memberId)
        {
            if (_recognitionCache.TryGetValue(memberId, out var cache))
            {
                if ((DateTime.Now - cache.Time).TotalSeconds < CACHE_DURATION_SECONDS)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Record a recognition result in cache
        /// </summary>
        public static void CacheRecognition(int memberId, bool success)
        {
            _recognitionCache[memberId] = (DateTime.Now, success);
        }

        /// <summary>
        /// Clear cache for specific member or all
        /// </summary>
        public static void ClearCache(int? memberId = null)
        {
            if (memberId.HasValue)
                _recognitionCache.Remove(memberId.Value);
            else
                _recognitionCache.Clear();
        }

        #endregion

        #region LockBits Optimized Comparison

        /// <summary>
        /// Compare two images using LockBits (10-50x faster than GetPixel)
        /// Returns similarity score 0.0 to 1.0
        /// </summary>
        public static double CompareFacesOptimized(Bitmap img1, Bitmap img2, int targetSize = 64)
        {
            try
            {
                // Resize to same dimensions for comparison
                using (Bitmap bmp1 = new Bitmap(img1, new Size(targetSize, targetSize)))
                using (Bitmap bmp2 = new Bitmap(img2, new Size(targetSize, targetSize)))
                {
                    // Get histograms using LockBits
                    int[] hist1 = GetColorHistogramFast(bmp1);
                    int[] hist2 = GetColorHistogramFast(bmp2);

                    // Calculate histogram correlation
                    return CalculateHistogramCorrelation(hist1, hist2);
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Extract color histogram using LockBits (Fast)
        /// 256 bins for each RGB channel = 768 total bins
        /// </summary>
        private static int[] GetColorHistogramFast(Bitmap bmp)
        {
            int[] histogram = new int[768]; // 256 R + 256 G + 256 B

            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

            try
            {
                int stride = bmpData.Stride;
                int bytes = Math.Abs(stride) * bmp.Height;
                byte[] pixels = new byte[bytes];
                Marshal.Copy(bmpData.Scan0, pixels, 0, bytes);

                for (int y = 0; y < bmp.Height; y++)
                {
                    int rowOffset = y * stride;
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        int idx = rowOffset + (x * 3);
                        byte b = pixels[idx];
                        byte g = pixels[idx + 1];
                        byte r = pixels[idx + 2];

                        histogram[r]++;           // R: 0-255
                        histogram[256 + g]++;     // G: 256-511
                        histogram[512 + b]++;     // B: 512-767
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(bmpData);
            }

            return histogram;
        }

        /// <summary>
        /// Calculate correlation coefficient between two histograms
        /// Returns 0.0 (no match) to 1.0 (identical)
        /// </summary>
        private static double CalculateHistogramCorrelation(int[] h1, int[] h2)
        {
            // Calculate means
            double mean1 = 0, mean2 = 0;
            for (int i = 0; i < h1.Length; i++)
            {
                mean1 += h1[i];
                mean2 += h2[i];
            }
            mean1 /= h1.Length;
            mean2 /= h2.Length;

            // Calculate correlation coefficient (Pearson)
            double numerator = 0;
            double denom1 = 0, denom2 = 0;

            for (int i = 0; i < h1.Length; i++)
            {
                double diff1 = h1[i] - mean1;
                double diff2 = h2[i] - mean2;
                numerator += diff1 * diff2;
                denom1 += diff1 * diff1;
                denom2 += diff2 * diff2;
            }

            double denominator = Math.Sqrt(denom1 * denom2);
            if (denominator == 0) return 0;

            double correlation = numerator / denominator;
            
            // Normalize to 0-1 range (correlation can be -1 to 1)
            return (correlation + 1) / 2;
        }

        #endregion

        #region Face Detection (Skin Tone Based - Improved)

        /// <summary>
        /// Detect if there's a probable face in the center of the image
        /// Returns confidence score 0.0 to 1.0
        /// </summary>
        public static double DetectFaceConfidence(Bitmap bmp)
        {
            try
            {
                int skinPixels = 0;
                int totalChecked = 0;

                Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

                try
                {
                    int stride = bmpData.Stride;
                    byte[] pixels = new byte[Math.Abs(stride) * bmp.Height];
                    Marshal.Copy(bmpData.Scan0, pixels, 0, pixels.Length);

                    // Check center 60% of image
                    int startX = bmp.Width / 5;
                    int endX = startX * 4;
                    int startY = bmp.Height / 5;
                    int endY = startY * 4;

                    // Step 3 pixels for better accuracy vs original 5
                    for (int y = startY; y < endY; y += 3)
                    {
                        int rowOffset = y * stride;
                        for (int x = startX; x < endX; x += 3)
                        {
                            int idx = rowOffset + (x * 3);
                            byte b = pixels[idx];
                            byte g = pixels[idx + 1];
                            byte r = pixels[idx + 2];

                            if (IsSkinTone(r, g, b))
                            {
                                skinPixels++;
                            }
                            totalChecked++;
                        }
                    }
                }
                finally
                {
                    bmp.UnlockBits(bmpData);
                }

                return totalChecked > 0 ? (double)skinPixels / totalChecked : 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Check if pixel is likely skin tone (RGB rules)
        /// </summary>
        private static bool IsSkinTone(byte r, byte g, byte b)
        {
            // RGB Rule for skin detection (works for most skin tones)
            // R > 95, G > 40, B > 20
            // Max - Min > 15
            // |R - G| > 15
            // R > G, R > B
            return (r > 95 && g > 40 && b > 20 &&
                    Math.Max(Math.Max(r, g), b) - Math.Min(Math.Min(r, g), b) > 15 &&
                    Math.Abs(r - g) > 15 &&
                    r > g && r > b);
        }

        #endregion

        #region Fingerprint Generation

        /// <summary>
        /// Generate a compact fingerprint (tiny image) for fast comparison
        /// Uses LockBits for speed
        /// </summary>
        public static byte[] GenerateFingerprint(Bitmap original, int size = 32)
        {
            try
            {
                using (Bitmap tiny = new Bitmap(original, new Size(size, size)))
                {
                    // Convert to grayscale bytes for compact storage
                    byte[] fingerprint = new byte[size * size];

                    Rectangle rect = new Rectangle(0, 0, size, size);
                    BitmapData data = tiny.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);

                    try
                    {
                        int stride = data.Stride;
                        byte[] pixels = new byte[Math.Abs(stride) * size];
                        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);

                        for (int y = 0; y < size; y++)
                        {
                            int rowOffset = y * stride;
                            for (int x = 0; x < size; x++)
                            {
                                int idx = rowOffset + (x * 3);
                                // Grayscale = 0.299R + 0.587G + 0.114B
                                byte gray = (byte)(pixels[idx + 2] * 0.299 + 
                                                   pixels[idx + 1] * 0.587 + 
                                                   pixels[idx] * 0.114);
                                fingerprint[y * size + x] = gray;
                            }
                        }
                    }
                    finally
                    {
                        tiny.UnlockBits(data);
                    }

                    return fingerprint;
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Compare two fingerprints (byte arrays)
        /// Returns similarity 0.0 to 1.0
        /// </summary>
        public static double CompareFingerprints(byte[] fp1, byte[] fp2)
        {
            if (fp1 == null || fp2 == null || fp1.Length != fp2.Length)
                return 0;

            double totalDiff = 0;
            for (int i = 0; i < fp1.Length; i++)
            {
                totalDiff += Math.Abs(fp1[i] - fp2[i]) / 255.0;
            }

            return 1.0 - (totalDiff / fp1.Length);
        }

        #endregion
    }
}
