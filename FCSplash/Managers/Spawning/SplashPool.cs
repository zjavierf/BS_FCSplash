using System.Collections;
using FCSplash.Configuration;
using FCSplash.Managers.Animation;
using FCSplash.Managers.Images;
using FCSplash.Utils.Gifs;
using UnityEngine;
using UnityEngine.UI;

namespace FCSplash.Managers.Spawning;

public static class SplashPool
{
    public static GameObject? ActiveCanvas { get; set; }
    public static GameObject? PooledCanvas { get; private set; }
    public static GameObject? PooledContainer { get; private set; }
    public static SplashAnimator? PooledAnimator { get; private set; }
    public static SplashHoverMotion? PooledHoverMotion { get; private set; }
    public static RectTransform? PooledTextParentRect { get; set; }
    public static GameObject? PooledImageObj { get; private set; }
    public static Image? PooledImageView { get; private set; }
    public static RectTransform? PooledImageRect { get; private set; }
    public static GifAnimator? PooledGifAnimator { get; private set; }

    public static bool HasCoreComponents =>
        PooledCanvas != null &&
        PooledContainer != null &&
        PooledAnimator != null &&
        PooledImageObj != null &&
        PooledImageView != null &&
        PooledImageRect != null;

    public static IEnumerator WarmPoolRoutine()
    {
        var genCfg = PluginConfig.Instance.General;
        var txtCfg = PluginConfig.Instance.Text;

        if (PooledCanvas != null)
        {
            Object.DontDestroyOnLoad(PooledCanvas);
            SplashTextCache.RefreshTextStackIfNeeded(txtCfg);
            yield break;
        }

        CreatePoolBase(genCfg.ZPositionDistance);

        yield return null;

        SplashTextCache.BuildAndCacheTextStack(txtCfg);

        yield return null;

        CreateImageObject();
        PooledCanvas!.SetActive(false);
    }

    public static void WarmPool()
    {
        var genCfg = PluginConfig.Instance.General;
        var txtCfg = PluginConfig.Instance.Text;

        if (PooledCanvas != null)
        {
            Object.DontDestroyOnLoad(PooledCanvas);
            SplashTextCache.RefreshTextStackIfNeeded(txtCfg);
            return;
        }

        CreatePoolBase(genCfg.ZPositionDistance);
        SplashTextCache.BuildAndCacheTextStack(txtCfg);
        CreateImageObject();
        PooledCanvas!.SetActive(false);
    }

    public static void HidePooledDisplay()
    {
        if (PooledGifAnimator != null)
        {
            PooledGifAnimator.enabled = false;
        }

        if (PooledAnimator != null)
        {
            PooledAnimator.enabled = false;
        }

        if (PooledHoverMotion != null)
        {
            PooledHoverMotion.ResetPosition();
        }

        if (PooledCanvas != null)
        {
            PooledCanvas.SetActive(false);
        }
    }

    public static void DespawnActiveDisplay()
    {
        HidePooledDisplay();
        ActiveCanvas = null;
    }

    public static void ClearImageMaterialReference()
    {
        if (PooledImageView != null)
        {
            PooledImageView.sprite = null;
            PooledImageView.material = null;
        }
    }

    public static void DestroyPool()
    {
        ClearImageMaterialReference();

        if (ActiveCanvas != null && ActiveCanvas != PooledCanvas)
        {
            Object.Destroy(ActiveCanvas);
        }
        ActiveCanvas = null;

        if (PooledCanvas != null)
        {
            Object.Destroy(PooledCanvas);
        }

        SplashTextBuilder.CleanupMaterials();
        SplashTextCache.ResetTrackedState();

        PooledCanvas = null;
        PooledContainer = null;
        PooledAnimator = null;
        PooledHoverMotion = null;
        PooledTextParentRect = null;
        PooledImageObj = null;
        PooledImageView = null;
        PooledImageRect = null;
        PooledGifAnimator = null;
    }

    private static void CreatePoolBase(float zPositionDistance)
    {
        PooledCanvas = new GameObject("FcSplashCanvas_Pool");
        Object.DontDestroyOnLoad(PooledCanvas);

        Canvas canvas = PooledCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = PooledCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

        PooledContainer = new GameObject("SplashContainer");
        PooledContainer.transform.SetParent(PooledCanvas.transform, false);
        PooledContainer.transform.localPosition = Vector3.zero;
        PooledContainer.transform.localScale = Vector3.zero;

        PooledAnimator = PooledCanvas.AddComponent<SplashAnimator>();
        PooledAnimator.enabled = false;

        PooledHoverMotion = PooledCanvas.AddComponent<SplashHoverMotion>();
        PooledHoverMotion.enabled = false;

        PooledCanvas.transform.position = new Vector3(0f, 1.05f, zPositionDistance);
    }

    private static void CreateImageObject()
    {
        PooledImageObj = new GameObject("SplashImage");
        PooledImageObj.transform.SetParent(PooledContainer!.transform, false);

        PooledImageView = PooledImageObj.AddComponent<Image>();
        PooledImageView.color = Color.white;
        PooledImageView.preserveAspect = true;
        PooledImageView.raycastTarget = false;
        if (SplashImageCache.CachedMaterial != null)
        {
            PooledImageView.material = SplashImageCache.CachedMaterial;
        }

        PooledImageRect = PooledImageView.rectTransform;
        PooledImageRect.anchorMin = new Vector2(0.5f, 0.5f);
        PooledImageRect.anchorMax = new Vector2(0.5f, 0.5f);
        PooledImageRect.pivot = new Vector2(0.5f, 0f);
        PooledImageRect.sizeDelta = new Vector2(280, 280);
        PooledImageRect.localRotation = Quaternion.identity;
        PooledImageRect.localScale = Vector3.one;

        PooledGifAnimator = PooledImageObj.AddComponent<GifAnimator>();
        PooledGifAnimator.enabled = false;
    }
}