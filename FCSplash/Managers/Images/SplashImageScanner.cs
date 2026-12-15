using System;
using System.Collections.Generic;
using System.IO;
using IPA.Utilities;

namespace FCSplash.Managers.Images;

internal static class SplashImageScanner
{
    internal const string FallbackKey = "__FALLBACK__";

    internal static readonly string[] SupportedImageExtensions =
    [
        ".gif", ".jfi", ".jfif", ".jif", ".jpe", ".jpeg", ".jpg", ".png", ".webp"
    ];

    public static bool IsSupportedExtension(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        string ext = Path.GetExtension(path).ToLowerInvariant();
        for (int i = 0; i < SupportedImageExtensions.Length; i++)
        {
            if (SupportedImageExtensions[i] == ext)
            {
                return true;
            }
        }
        return false;
    }

    public static void ScanFolder(List<string> availablePaths)
    {
        availablePaths.Clear();
        string folderPath = Path.Combine(UnityGame.UserDataPath, "FCSplash", "Images & Gifs");
        Directory.CreateDirectory(folderPath);

        foreach (string file in Directory.GetFiles(folderPath))
        {
            if (IsSupportedExtension(file))
            {
                availablePaths.Add(file);
            }
        }
    }
}