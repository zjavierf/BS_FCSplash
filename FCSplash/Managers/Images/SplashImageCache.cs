using System;
using System.Collections;
using System.Collections.Generic;
using FCSplash.Configuration;
using FCSplash.Managers.Spawning;
using FCSplash.Utils;
using UnityEngine;

namespace FCSplash.Managers.Images;

public static class SplashImageCache
{
    private static readonly Dictionary<string, List<Sprite>> ImageLibrary = new();
    private static readonly Dictionary<string, List<float>> DelayLibrary = new();
    private static readonly List<string> AvailableImagePaths = new();

    private static Material? _cachedMaterial;
    private static Coroutine? _activeReloadRoutine;
    private static bool _isPreloaded;
    private static bool _loadedRoundCorners;

    public static Material? CachedMaterial => _cachedMaterial;
    public static bool IsReloading => _activeReloadRoutine != null;

    public static void TriggerReloadOnToggle()
    {
        StopActiveReloadRoutine();
        _activeReloadRoutine = SharedCoroutineStarter.Instance.StartCoroutine(RunToggleReloadRoutine());
    }

    private static void EnsureReloadStarted()
    {
        if (_activeReloadRoutine == null)
        {
            _activeReloadRoutine = SharedCoroutineStarter.Instance.StartCoroutine(RunToggleReloadRoutine());
        }
    }

    private static void StopActiveReloadRoutine()
    {
        if (_activeReloadRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_activeReloadRoutine);
            _activeReloadRoutine = null;
        }
    }

    private static IEnumerator RunToggleReloadRoutine()
    {
        try
        {
            yield return PreloadAssetsRoutine(forceReload: true);
        }
        finally
        {
            _activeReloadRoutine = null;
        }
    }

    public static void PreloadAssets(bool forceReload = false)
    {
        bool roundCorners = PluginConfig.Instance.General.EnableRoundCorners;
        if (!forceReload && _isPreloaded && _loadedRoundCorners == roundCorners && ImageLibrary.Count > 0)
        {
            return;
        }

        ClearCacheInternal(stopReloadRoutine: false);
        _loadedRoundCorners = roundCorners;

        try
        {
            SplashImageScanner.ScanFolder(AvailableImagePaths);

            if (AvailableImagePaths.Count == 0)
            {
                if (SplashImageLoader.TryLoadFallback(roundCorners, out List<Sprite> fallbackSprites, out List<float> fallbackDelays) && fallbackSprites.Count > 0)
                {
                    AvailableImagePaths.Add(SplashImageScanner.FallbackKey);
                    ImageLibrary[SplashImageScanner.FallbackKey] = fallbackSprites;
                    DelayLibrary[SplashImageScanner.FallbackKey] = fallbackDelays;
                }
            }
            else
            {
                List<string> validPaths = new(AvailableImagePaths.Count);
                for (int i = 0; i < AvailableImagePaths.Count; i++)
                {
                    string imagePath = AvailableImagePaths[i];
                    if (SplashImageLoader.TryLoadImage(imagePath, roundCorners, out List<Sprite> sprites, out List<float> delays) && sprites.Count > 0)
                    {
                        ImageLibrary[imagePath] = sprites;
                        DelayLibrary[imagePath] = delays;
                        validPaths.Add(imagePath);
                    }
                }

                AvailableImagePaths.Clear();
                AvailableImagePaths.AddRange(validPaths);
            }

            _cachedMaterial ??= SplashSpriteMaterialLoader.LoadSpriteMaterial();
            _isPreloaded = true;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashImageCache] Failed to preload assets: {ex.Message}");
        }
    }

    public static IEnumerator PreloadAssetsRoutine(bool forceReload = false)
    {
        bool roundCorners = PluginConfig.Instance.General.EnableRoundCorners;
        if (!forceReload && _isPreloaded && _loadedRoundCorners == roundCorners && ImageLibrary.Count > 0)
        {
            yield break;
        }

        ClearCacheInternal(stopReloadRoutine: false);
        _loadedRoundCorners = roundCorners;

        try
        {
            SplashImageScanner.ScanFolder(AvailableImagePaths);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashImageCache] Failed to scan image folder: {ex.Message}");
            yield break;
        }

        if (AvailableImagePaths.Count == 0)
        {
            if (SplashImageLoader.TryLoadFallback(roundCorners, out List<Sprite> fallbackSprites, out List<float> fallbackDelays) && fallbackSprites.Count > 0)
            {
                AvailableImagePaths.Add(SplashImageScanner.FallbackKey);
                ImageLibrary[SplashImageScanner.FallbackKey] = fallbackSprites;
                DelayLibrary[SplashImageScanner.FallbackKey] = fallbackDelays;
            }
            yield return null;
        }
        else
        {
            List<string> validPaths = new(AvailableImagePaths.Count);
            for (int i = 0; i < AvailableImagePaths.Count; i++)
            {
                string imagePath = AvailableImagePaths[i];
                bool loaded = false;
                yield return SplashImageLoader.LoadImageRoutine(
                    imagePath,
                    roundCorners,
                    (sprites, delays) =>
                    {
                        if (sprites.Count > 0)
                        {
                            ImageLibrary[imagePath] = sprites;
                            DelayLibrary[imagePath] = delays;
                            validPaths.Add(imagePath);
                            loaded = true;
                        }
                    });

                if (!loaded)
                {
                    ImageLibrary.Remove(imagePath);
                    DelayLibrary.Remove(imagePath);
                }

                yield return null;
            }

            AvailableImagePaths.Clear();
            AvailableImagePaths.AddRange(validPaths);
        }

        try
        {
            _cachedMaterial ??= SplashSpriteMaterialLoader.LoadSpriteMaterial();
            _isPreloaded = true;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashImageCache] Failed to load sprite material: {ex.Message}");
        }
    }

    public static void ClearCache()
    {
        ClearCacheInternal(stopReloadRoutine: true);
    }

    private static void ClearCacheInternal(bool stopReloadRoutine)
    {
        if (stopReloadRoutine)
        {
            StopActiveReloadRoutine();
        }

        SplashPool.ClearImageMaterialReference();
        SplashImageDisposer.DestroyLibrary(ImageLibrary);
        DelayLibrary.Clear();
        AvailableImagePaths.Clear();
        SplashImageDisposer.DestroyMaterial(ref _cachedMaterial);

        _isPreloaded = false;
        SplashImageSelector.Reset();
    }

    public static bool TryGetImageData(PluginConfig.GeneralSettings genCfg, out List<Sprite> sprites, out List<float>? delays)
    {
        sprites = [];
        delays = null;

        if (!_isPreloaded || _loadedRoundCorners != genCfg.EnableRoundCorners)
        {
            EnsureReloadStarted();
            return false;
        }

        string? chosenPath = SplashImageSelector.PickImagePath(AvailableImagePaths, genCfg);
        if (chosenPath == null) return false;

        if (!ImageLibrary.TryGetValue(chosenPath, out List<Sprite>? activeSprites) || activeSprites.Count == 0)
        {
            return false;
        }

        sprites = activeSprites;
        DelayLibrary.TryGetValue(chosenPath, out delays);
        return true;
    }
}