using System;
using System.Diagnostics;
using System.IO;
using FCSplash.Utils.Helpers;

namespace FCSplash.UI.MediaBrowser;

public sealed class MediaAssetFileService
{
    private readonly string _fallbackIconPath;

    public MediaAssetFileService(string fallbackIconPath)
    {
        _fallbackIconPath = fallbackIconPath;
    }

    public void EnsureFallbackIcon()
    {
        if (File.Exists(_fallbackIconPath)) return;

        try
        {
            byte[]? bytes = EmbeddedResourceHelper.ReadResourceBytes("FCSplash.Resources.UI.pixel.png");
            if (bytes == null || bytes.Length == 0) return;

            string? directory = Path.GetDirectoryName(_fallbackIconPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory!);
            }

            File.WriteAllBytes(_fallbackIconPath, bytes);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"Failed to extract fallback icon to UserData/FCSplash/Assets: {ex.Message}");
        }
    }

    public void OpenDirectory(string? folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath)) return;

        try
        {
            Directory.CreateDirectory(folderPath!);
            Process.Start(new ProcessStartInfo
            {
                FileName = folderPath!,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[FCSplash] Failed to open folder '{folderPath}': {ex.Message}");
        }
    }

    public bool TryDeleteToRecycleBin(string? filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return false;

        try
        {
            if (RecycleBinHelper.MoveToRecycleBin(filePath!))
            {
                return true;
            }

            Plugin.Log.Error("[FCSplash] Windows API failed to move file to Recycle Bin.");
            return false;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[FCSplash] Failed to send file to Recycle Bin: {ex.Message}");
            return false;
        }
    }
}