using System;
using System.IO;
using System.Reflection;

namespace FCSplash.Utils.Helpers;

public static class EmbeddedResourceHelper
{
    private static readonly Assembly ExecutingAsm = Assembly.GetExecutingAssembly();

    public static string? FindResourceNameEndingWith(string suffix)
    {
        string[] names = ExecutingAsm.GetManifestResourceNames();
        for (int i = 0; i < names.Length; i++)
        {
            string name = names[i];
            if (name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            {
                return name;
            }
        }
        return null;
    }

    public static byte[]? ReadResourceBytes(string exactOrSuffixName)
    {
        try
        {
            using Stream? stream = ExecutingAsm.GetManifestResourceStream(exactOrSuffixName)
                                   ?? OpenBySuffix(exactOrSuffixName);
            if (stream == null) return null;

            using MemoryStream ms = stream.CanSeek ? new MemoryStream((int)stream.Length) : new MemoryStream();
            stream.CopyTo(ms);
            return ms.ToArray();
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[EmbeddedResourceHelper] Failed to read resource '{exactOrSuffixName}': {ex.Message}");
            return null;
        }
    }

    public static Stream? OpenResourceStream(string exactOrSuffixName)
    {
        try
        {
            return ExecutingAsm.GetManifestResourceStream(exactOrSuffixName) ?? OpenBySuffix(exactOrSuffixName);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[EmbeddedResourceHelper] Failed to open resource stream '{exactOrSuffixName}': {ex.Message}");
            return null;
        }
    }

    private static Stream? OpenBySuffix(string suffix)
    {
        string? matched = FindResourceNameEndingWith(suffix);
        return matched != null ? ExecutingAsm.GetManifestResourceStream(matched) : null;
    }
}