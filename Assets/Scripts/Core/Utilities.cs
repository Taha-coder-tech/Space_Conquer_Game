// Location: Assets/Scripts/Core/Utilities.cs
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SpaceConquest
{
    /// <summary>
    /// Static utility functions used throughout the game
    /// </summary>
    public static class Utilities
    {
        // ═══════════════════════════════════════════
        // MATH UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Remap a value from one range to another
        /// </summary>
        public static float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
        {
            return toMin + (value - fromMin) * (toMax - toMin) / (fromMax - fromMin);
        }
        
        /// <summary>
        /// Clamp and remap a value
        /// </summary>
        public static float RemapClamped(float value, float fromMin, float fromMax, float toMin, float toMax)
        {
            value = Mathf.Clamp(value, fromMin, fromMax);
            return Remap(value, fromMin, fromMax, toMin, toMax);
        }
        
        /// <summary>
        /// Check if two floats are approximately equal
        /// </summary>
        public static bool Approximately(float a, float b, float tolerance = 0.001f)
        {
            return Mathf.Abs(a - b) < tolerance;
        }
        
        /// <summary>
        /// Get a random point inside a circle
        /// </summary>
        public static Vector2 RandomPointInCircle(float radius)
        {
            float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            float r = Mathf.Sqrt(UnityEngine.Random.Range(0f, 1f)) * radius;
            return new Vector2(Mathf.Cos(angle) * r, Mathf.Sin(angle) * r);
        }
        
        /// <summary>
        /// Get a random point on a circle's edge
        /// </summary>
        public static Vector2 RandomPointOnCircle(float radius)
        {
            float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
            return new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius);
        }
        
        // ═══════════════════════════════════════════
        // STRING UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Format a number with K/M suffix
        /// </summary>
        public static string FormatNumber(int number)
        {
            if (number >= 1000000)
                return (number / 1000000f).ToString("0.#") + "M";
            if (number >= 1000)
                return (number / 1000f).ToString("0.#") + "K";
            return number.ToString();
        }
        
        /// <summary>
        /// Format a number with commas
        /// </summary>
        public static string FormatNumberWithCommas(int number)
        {
            return number.ToString("N0");
        }
        
        /// <summary>
        /// Format time as MM:SS
        /// </summary>
        public static string FormatTime(float seconds)
        {
            int minutes = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            return $"{minutes:00}:{secs:00}";
        }
        
        /// <summary>
        /// Format time as HH:MM:SS
        /// </summary>
        public static string FormatTimeLong(float seconds)
        {
            int hours = Mathf.FloorToInt(seconds / 3600f);
            int minutes = Mathf.FloorToInt((seconds % 3600f) / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            
            if (hours > 0)
                return $"{hours:00}:{minutes:00}:{secs:00}";
            return $"{minutes:00}:{secs:00}";
        }
        
        /// <summary>
        /// Format time span as readable string
        /// </summary>
        public static string FormatTimeSpan(TimeSpan timeSpan)
        {
            if (timeSpan.TotalDays >= 1)
                return $"{(int)timeSpan.TotalDays}d {timeSpan.Hours}h";
            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours}h {timeSpan.Minutes}m";
            if (timeSpan.TotalMinutes >= 1)
                return $"{(int)timeSpan.TotalMinutes}m {timeSpan.Seconds}s";
            return $"{timeSpan.Seconds}s";
        }
        
        // ═══════════════════════════════════════════
        // COLOR UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Create color from hex string
        /// </summary>
        public static Color HexToColor(string hex)
        {
            if (hex.StartsWith("#"))
                hex = hex.Substring(1);
            
            if (hex.Length == 6)
            {
                float r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                return new Color(r, g, b);
            }
            
            if (hex.Length == 8)
            {
                float r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                float a = int.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber) / 255f;
                return new Color(r, g, b, a);
            }
            
            return Color.white;
        }
        
        /// <summary>
        /// Convert color to hex string
        /// </summary>
        public static string ColorToHex(Color color, bool includeAlpha = false)
        {
            if (includeAlpha)
                return ColorUtility.ToHtmlStringRGBA(color);
            return ColorUtility.ToHtmlStringRGB(color);
        }
        
        /// <summary>
        /// Darken a color
        /// </summary>
        public static Color Darken(Color color, float amount)
        {
            return new Color(
                color.r * (1f - amount),
                color.g * (1f - amount),
                color.b * (1f - amount),
                color.a
            );
        }
        
        /// <summary>
        /// Lighten a color
        /// </summary>
        public static Color Lighten(Color color, float amount)
        {
            return new Color(
                color.r + (1f - color.r) * amount,
                color.g + (1f - color.g) * amount,
                color.b + (1f - color.b) * amount,
                color.a
            );
        }
        
        // ═══════════════════════════════════════════
        // TRANSFORM UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Get all children of a transform
        /// </summary>
        public static List<Transform> GetChildren(Transform parent)
        {
            List<Transform> children = new List<Transform>();
            for (int i = 0; i < parent.childCount; i++)
            {
                children.Add(parent.GetChild(i));
            }
            return children;
        }
        
        /// <summary>
        /// Destroy all children of a transform
        /// </summary>
        public static void DestroyChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                UnityEngine.Object.Destroy(parent.GetChild(i).gameObject);
            }
        }
        
        /// <summary>
        /// Set layer recursively
        /// </summary>
        public static void SetLayerRecursively(GameObject obj, int layer)
        {
            obj.layer = layer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }
        
        // ═══════════════════════════════════════════
        // COLLECTION UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Shuffle a list in place
        /// </summary>
        public static void Shuffle<T>(List<T> list)
        {
            int n = list.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
        
        /// <summary>
        /// Get random element from list
        /// </summary>
        public static T GetRandom<T>(List<T> list)
        {
            if (list == null || list.Count == 0) return default;
            return list[UnityEngine.Random.Range(0, list.Count)];
        }
        
        /// <summary>
        /// Get random element from array
        /// </summary>
        public static T GetRandom<T>(T[] array)
        {
            if (array == null || array.Length == 0) return default;
            return array[UnityEngine.Random.Range(0, array.Length)];
        }
        
        // ═══════════════════════════════════════════
        // COROUTINE UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Wait for condition to be true
        /// </summary>
        public static IEnumerator WaitUntil(Func<bool> condition, float timeout = 10f)
        {
            float elapsed = 0f;
            while (!condition() && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }
        }
        
        /// <summary>
        /// Delay then execute action
        /// </summary>
        public static IEnumerator DelayedAction(float delay, Action action)
        {
            yield return new WaitForSeconds(delay);
            action?.Invoke();
        }
        
        /// <summary>
        /// Delay (unscaled) then execute action
        /// </summary>
        public static IEnumerator DelayedActionRealtime(float delay, Action action)
        {
            yield return new WaitForSecondsRealtime(delay);
            action?.Invoke();
        }
        
        // ═══════════════════════════════════════════
        // PLATFORM UTILITIES
        // ═══════════════════════════════════════════
        
        /// <summary>
        /// Check if running on mobile
        /// </summary>
        public static bool IsMobile()
        {
            #if UNITY_ANDROID || UNITY_IOS
            return true;
            #else
            return false;
            #endif
        }
        
        /// <summary>
        /// Check if running in editor
        /// </summary>
        public static bool IsEditor()
        {
            #if UNITY_EDITOR
            return true;
            #else
            return false;
            #endif
        }
        
        /// <summary>
        /// Get platform name
        /// </summary>
        public static string GetPlatformName()
        {
            #if UNITY_ANDROID
            return "Android";
            #elif UNITY_IOS
            return "iOS";
            #elif UNITY_WEBGL
            return "WebGL";
            #elif UNITY_STANDALONE_WIN
            return "Windows";
            #elif UNITY_STANDALONE_OSX
            return "macOS";
            #else
            return "Unknown";
            #endif
        }
    }
}