using System;
using System.Reflection;

namespace FCSplash.Replays;

public static class BeatLeaderReplayDetector
{
    private const string LauncherTypeName = "BeatLeader.Replayer.ReplayerLauncher";
    private const string FlagPropertyName = "IsStartedAsReplay";

    private static PropertyInfo? _isStartedAsReplayProperty;

    public static bool IsBeatLeaderReplayActive()
    {
        try
        {
            PropertyInfo? flagProperty = GetReplayFlagProperty();
            if (flagProperty == null)
            {
                return false;
            }

            return flagProperty.GetValue(null) is bool isReplay && isReplay;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[BeatLeaderReplayDetector] Failed to read replay state: {ex.Message}");
            _isStartedAsReplayProperty = null;
            return false;
        }
    }

    private static PropertyInfo? GetReplayFlagProperty()
    {
        if (_isStartedAsReplayProperty != null &&
            _isStartedAsReplayProperty.DeclaringType?.Assembly != null)
        {
            return _isStartedAsReplayProperty;
        }

        _isStartedAsReplayProperty = null;

        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            Assembly assembly = assemblies[i];
            if (assembly == null) continue;

            Type? launcherType = assembly.GetType(LauncherTypeName, throwOnError: false);
            if (launcherType == null) continue;

            _isStartedAsReplayProperty = launcherType.GetProperty(
                FlagPropertyName,
                BindingFlags.Public | BindingFlags.Static);
            if (_isStartedAsReplayProperty != null)
            {
                return _isStartedAsReplayProperty;
            }
        }

        return null;
    }
}