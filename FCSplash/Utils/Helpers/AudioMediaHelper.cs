using System;
using System.IO;
using UnityEngine;

namespace FCSplash.Utils.Helpers;

public static class AudioMediaHelper
{
    public static readonly string[] SupportedExtensions = [".wav", ".ogg", ".mp3"];

    public static bool IsSupportedExtension(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        for (int i = 0; i < SupportedExtensions.Length; i++)
        {
            if (SupportedExtensions[i] == ext)
            {
                return true;
            }
        }
        return false;
    }

    public static AudioType GetAudioType(string path)
    {
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".ogg" => AudioType.OGGVORBIS,
            ".mp3" => AudioType.MPEG,
            _ => AudioType.WAV
        };
    }

    public static string ToFileUri(string path)
    {
        try
        {
            return new Uri(path).AbsoluteUri;
        }
        catch
        {
            return "file://" + path;
        }
    }

    public static string FormatTruncatedLabel(string path, int maxLength = 15)
    {
        if (string.IsNullOrEmpty(path)) return string.Empty;
        string name = Path.GetFileName(path);
        if (name.Length <= maxLength) return name;
        int keep = Math.Max(1, maxLength - 2);
        return $"{name.Substring(0, keep)}...";
    }
}