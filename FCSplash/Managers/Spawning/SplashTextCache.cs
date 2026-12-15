using System;
using FCSplash.Configuration;
using UnityEngine;

namespace FCSplash.Managers.Spawning;

public static class SplashTextCache
{
    private static bool _lastBuilt3DText;
    private static string _lastBuiltTextContent = string.Empty;
    private static int _lastBuiltFontSize;
    private static bool _lastBuiltBold;
    private static bool _lastBuiltItalic;
    private static Color32 _lastBuiltColor;

    public static void ResetTrackedState()
    {
        _lastBuilt3DText = false;
        _lastBuiltTextContent = string.Empty;
        _lastBuiltFontSize = 0;
        _lastBuiltBold = false;
        _lastBuiltItalic = false;
        _lastBuiltColor = default;
    }

    public static void BuildAndCacheTextStack(PluginConfig.TextSettings txtCfg)
    {
        if (SplashPool.PooledContainer == null) return;

        if (SplashPool.PooledTextParentRect != null)
        {
            UnityEngine.Object.Destroy(SplashPool.PooledTextParentRect.gameObject);
            SplashPool.PooledTextParentRect = null;
        }

        SplashTextBuilder.CleanupMaterials();
        SplashPool.PooledTextParentRect = SplashTextBuilder.BuildTextStack(SplashPool.PooledContainer.transform, txtCfg);

        _lastBuilt3DText = txtCfg.Enable3DText;
        _lastBuiltTextContent = txtCfg.TextContent;
        _lastBuiltFontSize = txtCfg.FontSize;
        _lastBuiltBold = txtCfg.EnableBold;
        _lastBuiltItalic = txtCfg.EnableItalic;
        _lastBuiltColor = txtCfg.TextColor;
    }

    public static void RefreshTextStackIfNeeded(PluginConfig.TextSettings txtCfg)
    {
        Color32 currentColor = txtCfg.TextColor;
        bool textChanged =
            SplashPool.PooledTextParentRect == null ||
            _lastBuilt3DText != txtCfg.Enable3DText ||
            !string.Equals(_lastBuiltTextContent, txtCfg.TextContent, StringComparison.Ordinal) ||
            _lastBuiltFontSize != txtCfg.FontSize ||
            _lastBuiltBold != txtCfg.EnableBold ||
            _lastBuiltItalic != txtCfg.EnableItalic ||
            !_lastBuiltColor.Equals(currentColor);

        if (textChanged)
        {
            BuildAndCacheTextStack(txtCfg);
        }
    }
}