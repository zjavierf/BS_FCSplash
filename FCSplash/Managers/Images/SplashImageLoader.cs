using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using FCSplash.Utils.Helpers;
using UnityEngine;

namespace FCSplash.Managers.Images;

public static class SplashImageLoader
{
    private static readonly Vector2 SpritePivot = new(0.5f, 0.5f);
    private const float PixelsPerUnit = 100f;

    public static IEnumerator LoadImageRoutine(
        string imagePath,
        bool applyRoundCorners,
        Action<List<Sprite>, List<float>> onLoaded)
    {
        byte[] fileData;
        string ext;
        try
        {
            fileData = File.ReadAllBytes(imagePath);
            ext = Path.GetExtension(imagePath).ToLowerInvariant();
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashImageLoader] Failed to read image {Path.GetFileName(imagePath)}: {ex.Message}");
            yield break;
        }

        if (ext == ".gif")
        {
            yield return GifSpriteFactory.LoadGifRoutine(fileData, imagePath, applyRoundCorners, onLoaded);
            yield break;
        }

        if (!TryDecodeStaticTexture(fileData, applyRoundCorners, out Texture2D? singleTex) || singleTex == null)
        {
            yield break;
        }

        List<Sprite> sprites = new(1);
        List<float> delays = new(1);
        if (!TryAppendStaticSprite(singleTex, applyRoundCorners, sprites, delays, imagePath))
        {
            yield break;
        }

        onLoaded(sprites, delays);
    }

    public static bool TryLoadImage(string imagePath, bool applyRoundCorners, out List<Sprite> sprites, out List<float> delays)
    {
        sprites = new List<Sprite>();
        delays = new List<float>();

        try
        {
            byte[] fileData = File.ReadAllBytes(imagePath);
            string ext = Path.GetExtension(imagePath).ToLowerInvariant();

            if (ext == ".gif")
            {
                return GifSpriteFactory.TryLoadGif(fileData, imagePath, applyRoundCorners, out sprites, out delays);
            }

            if (!TryDecodeStaticTexture(fileData, applyRoundCorners, out Texture2D? singleTex) || singleTex == null)
            {
                return false;
            }

            if (!TryAppendStaticSprite(singleTex, applyRoundCorners, sprites, delays, imagePath))
            {
                return false;
            }

            return sprites.Count > 0;
        }
        catch (Exception ex)
        {
            sprites.Clear();
            delays.Clear();
            Plugin.Log.Error($"[SplashImageLoader] Failed to load image {Path.GetFileName(imagePath)}: {ex.Message}");
            return false;
        }
    }

    public static bool TryLoadFallback(bool applyRoundCorners, out List<Sprite> sprites, out List<float> delays)
    {
        sprites = new List<Sprite>(1);
        delays = new List<float>(1) { 1f };

        try
        {
            byte[]? fileData = EmbeddedResourceHelper.ReadResourceBytes("FCSplash.Resources.Fallbacks.NoImageFound.png");
            if (fileData == null || fileData.Length == 0) return false;

            if (!TryDecodeStaticTexture(fileData, applyRoundCorners, out Texture2D? fallbackTex) || fallbackTex == null)
            {
                return false;
            }

            sprites.Add(BuildSpriteFromTexture(fallbackTex, applyRoundCorners));
            return sprites.Count > 0;
        }
        catch (Exception ex)
        {
            sprites.Clear();
            delays.Clear();
            Plugin.Log.Error($"[SplashImageLoader] Failed to load embedded fallback image: {ex.Message}");
            return false;
        }
    }

    private static bool TryAppendStaticSprite(
        Texture2D singleTex,
        bool applyRoundCorners,
        List<Sprite> sprites,
        List<float> delays,
        string imagePath)
    {
        try
        {
            sprites.Add(BuildSpriteFromTexture(singleTex, applyRoundCorners));
            delays.Add(1f);
            return true;
        }
        catch (Exception ex)
        {
            UnityEngine.Object.Destroy(singleTex);
            Plugin.Log.Error($"[SplashImageLoader] Failed to build sprite {Path.GetFileName(imagePath)}: {ex.Message}");
            return false;
        }
    }

    private static bool TryDecodeStaticTexture(byte[] fileData, bool keepReadable, out Texture2D? resultTex)
    {
        resultTex = new Texture2D(2, 2, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        if (!resultTex.LoadImage(fileData, markNonReadable: !keepReadable))
        {
            UnityEngine.Object.Destroy(resultTex);
            resultTex = null;
            return false;
        }

        resultTex.filterMode = FilterMode.Bilinear;
        resultTex.wrapMode = TextureWrapMode.Clamp;
        return true;
    }

    private static Texture2D EnsureReadableRgba32(Texture2D source)
    {
        if (source.isReadable && source.format == TextureFormat.RGBA32)
        {
            return source;
        }

        RenderTexture previousActive = RenderTexture.active;
        RenderTexture rt = RenderTexture.GetTemporary(
            source.width,
            source.height,
            0,
            RenderTextureFormat.ARGB32,
            RenderTextureReadWrite.Default);

        try
        {
            Graphics.Blit(source, rt);
            RenderTexture.active = rt;

            Texture2D readableCopy = new(source.width, source.height, TextureFormat.RGBA32, false)
            {
                name = source.name,
                filterMode = source.filterMode,
                wrapMode = source.wrapMode
            };
            readableCopy.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            readableCopy.Apply(false, false);

            UnityEngine.Object.Destroy(source);
            return readableCopy;
        }
        finally
        {
            RenderTexture.active = previousActive;
            RenderTexture.ReleaseTemporary(rt);
        }
    }

    internal static Sprite BuildSpriteFromTexture(Texture2D tex, bool applyRoundCorners)
    {
        if (applyRoundCorners)
        {
            tex = EnsureReadableRgba32(tex);
            int width = tex.width;
            int height = tex.height;
            Color32[] pixels = tex.GetPixels32();
            ImageCornerProcessor.ApplyRoundedCorners(pixels, width, height);
            tex.SetPixels32(pixels);
            tex.Apply(false, false);
        }

        return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), SpritePivot, PixelsPerUnit);
    }

    internal static Texture2D CreateTexture(int width, int height)
    {
        return new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
    }
}