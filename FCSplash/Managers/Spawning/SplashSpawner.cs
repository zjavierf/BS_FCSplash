using System;
using System.Collections;
using System.Collections.Generic;
using FCSplash.Configuration;
using FCSplash.Managers.Images;
using UnityEngine;

namespace FCSplash.Managers.Spawning;

public static class SplashSpawner
{
    private static Camera? _cachedCamera;
    private static int _cachedCameraSceneHandle;

    private static bool IsValidCamera(Camera? cam)
    {
        return cam != null &&
               cam.isActiveAndEnabled &&
               cam.gameObject.scene.IsValid() &&
               cam.gameObject.scene.handle == _cachedCameraSceneHandle;
    }

    private static Camera? ResolveActiveCamera()
    {
        if (IsValidCamera(_cachedCamera))
        {
            return _cachedCamera;
        }

        _cachedCamera = null;
        _cachedCameraSceneHandle = 0;

        Camera? mainCam = Camera.main;
        if (mainCam != null && mainCam.isActiveAndEnabled && mainCam.gameObject.scene.IsValid())
        {
            _cachedCamera = mainCam;
            _cachedCameraSceneHandle = mainCam.gameObject.scene.handle;
            return _cachedCamera;
        }

        Camera[] cams = Resources.FindObjectsOfTypeAll<Camera>();
        for (int i = 0; i < cams.Length; i++)
        {
            Camera cam = cams[i];
            if (cam != null && cam.isActiveAndEnabled && cam.gameObject.scene.IsValid())
            {
                _cachedCamera = cam;
                _cachedCameraSceneHandle = cam.gameObject.scene.handle;
                return _cachedCamera;
            }
        }

        return null;
    }

    public static void InitializeOnStartup()
    {
        SplashImageCache.PreloadAssets();
        SplashPool.WarmPool();
    }

    public static void ClearCache()
    {
        _cachedCamera = null;
        _cachedCameraSceneHandle = 0;
        SplashImageCache.ClearCache();
        SplashPool.DestroyPool();
    }

    public static IEnumerator WarmPoolRoutine() => SplashPool.WarmPoolRoutine();

    public static void WarmPool() => SplashPool.WarmPool();

    public static void HidePooledDisplay() => SplashPool.HidePooledDisplay();

    public static void DespawnActiveDisplay() => SplashPool.DespawnActiveDisplay();

    public static GameObject? SpawnDisplay()
    {
        if (!PluginConfig.Instance.General.EnableMod)
        {
            HidePooledDisplay();
            return null;
        }

        try
        {
            var genCfg = PluginConfig.Instance.General;
            var txtCfg = PluginConfig.Instance.Text;
            var animCfg = PluginConfig.Instance.Animation;

            if (!SplashPool.HasCoreComponents)
            {
                SplashPool.WarmPool();
            }
            else
            {
                SplashTextCache.RefreshTextStackIfNeeded(txtCfg);
            }

            if (!SplashPool.HasCoreComponents)
            {
                return null;
            }

            GameObject canvasObj = SplashPool.PooledCanvas!;
            Canvas? canvas = canvasObj.GetComponent<Canvas>();
            Camera? activeCam = ResolveActiveCamera();

            if (canvas != null && activeCam != null && canvas.worldCamera != activeCam)
            {
                canvas.worldCamera = activeCam;
            }

            GameObject containerObj = SplashPool.PooledContainer!;
            RectTransform imageRect = SplashPool.PooledImageRect!;
            var imageView = SplashPool.PooledImageView!;
            RectTransform? textRect = SplashPool.PooledTextParentRect;

            bool hasVisibleText = txtCfg.EnableText && !string.IsNullOrWhiteSpace(txtCfg.TextContent);

            SplashPool.ActiveCanvas = canvasObj;
            canvasObj.transform.position = new Vector3(0f, 1.05f, genCfg.ZPositionDistance);
            containerObj.transform.localPosition = Vector3.zero;
            containerObj.transform.localRotation = Quaternion.identity;
            containerObj.transform.localScale = Vector3.zero;

            if (textRect != null)
            {
                textRect.gameObject.SetActive(hasVisibleText);
            }

            if (SplashImageCache.TryGetImageData(genCfg, out List<Sprite> activeSprites, out List<float>? activeDelays))
            {
                imageView.sprite = activeSprites[0];
                if (SplashPool.PooledGifAnimator != null)
                {
                    if (activeSprites.Count > 1 && activeDelays != null)
                    {
                        SplashPool.PooledGifAnimator.Initialize(activeSprites, activeDelays, imageView);
                    }
                    else
                    {
                        SplashPool.PooledGifAnimator.enabled = false;
                    }
                }
            }

            imageView.material = SplashImageCache.CachedMaterial;

            if (hasVisibleText && textRect != null)
            {
                const float fixedGap = 20f;
                float textTopY = textRect.anchoredPosition.y + (textRect.sizeDelta.y * 0.5f);
                imageRect.anchoredPosition = new Vector2(0, textTopY + fixedGap);
            }
            else
            {
                imageRect.anchoredPosition = new Vector2(0, -140);
            }

            canvasObj.SetActive(true);
            if (canvas != null)
            {
                canvas.enabled = true;
            }
            imageView.enabled = true;

            if (SplashPool.PooledGifAnimator != null && activeSprites != null && activeSprites.Count > 1)
            {
                SplashPool.PooledGifAnimator.enabled = true;
            }

            SplashPool.PooledAnimator!.Initialize(
                containerObj.transform,
                genCfg.GlobalScaleMultiplier,
                animCfg.AnimationDuration,
                animCfg.AnimationType);

            SplashPool.PooledHoverMotion?.Initialize(containerObj.transform, Vector3.zero, Vector3.zero);

            return canvasObj;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashSpawner] Failed to spawn splash display: {ex.Message}\n{ex.StackTrace}");
            return null;
        }
    }
}