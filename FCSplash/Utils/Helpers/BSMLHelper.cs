using System;
using System.IO;
using BeatSaberMarkupLanguage;
using IPA.Utilities;
using UnityEngine;

namespace FCSplash.Utils.Helpers;

public static class BSMLHelper
{
    public static string AssetsCacheFolder => Path.Combine(UnityGame.UserDataPath, "FCSplash", "Assets");

    public static void ExtractAndEnsureCache(string fileName, bool overwriteExisting = false)
    {
        try
        {
            Directory.CreateDirectory(AssetsCacheFolder);
            string destinationPath = Path.Combine(AssetsCacheFolder, fileName);

            byte[]? data = EmbeddedResourceHelper.ReadResourceBytes(fileName);
            if (data == null || data.Length == 0)
            {
                Plugin.Log.Error($"[BSMLHelper] Could not find embedded resource ending with '{fileName}'");
                return;
            }

            if (!overwriteExisting && File.Exists(destinationPath))
            {
                byte[] existingData = File.ReadAllBytes(destinationPath);
                if (existingData.Length == data.Length && ByteArraysEqual(existingData, data))
                {
                    return;
                }
            }

            File.WriteAllBytes(destinationPath, data);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[BSMLHelper] Failed to extract '{fileName}': {ex.Message}");
        }
    }

    public static void ParseFromCache(GameObject targetGameObject, object host, string fileName)
    {
        try
        {
            foreach (Transform child in targetGameObject.transform)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            string cachePath = Path.Combine(AssetsCacheFolder, fileName);
            if (!File.Exists(cachePath))
            {
                Plugin.Log.Error($"[BSMLHelper] Cache file not found: {cachePath}");
                return;
            }

            string content = File.ReadAllText(cachePath);
            BSMLParser.Instance.Parse(content, targetGameObject, host);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[BSMLHelper] Failed to parse '{fileName}': {ex.Message}");
        }
    }

    private static bool ByteArraysEqual(byte[] a, byte[] b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a.Length != b.Length) return false;

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) return false;
        }

        return true;
    }
}