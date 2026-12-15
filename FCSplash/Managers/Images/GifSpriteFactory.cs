using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using FCSplash.Utils.Gifs;
using UnityEngine;

namespace FCSplash.Managers.Images;

public static class GifSpriteFactory
{
    private const int GifFramesPerFrame = 4;

    public static IEnumerator LoadGifRoutine(
        byte[] fileData,
        string imagePath,
        bool applyRoundCorners,
        Action<List<Sprite>, List<float>> onLoaded)
    {
        List<GifFrameData> frames;
        try
        {
            using MemoryStream ms = new(fileData);
            using BinaryReader br = new(ms);
            frames = GifDecoder.Decode(br);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[GifSpriteFactory] Failed to decode GIF {Path.GetFileName(imagePath)}: {ex.Message}");
            yield break;
        }

        if (frames.Count == 0) yield break;

        List<Sprite> sprites = new(frames.Count);
        List<float> delays = new(frames.Count);

        for (int i = 0; i < frames.Count; i++)
        {
            if (!TryAppendFrame(frames[i], applyRoundCorners, sprites, delays, imagePath))
            {
                DestroySpritesAndTextures(sprites);
                yield break;
            }

            if ((i + 1) % GifFramesPerFrame == 0 && i + 1 < frames.Count)
            {
                yield return null;
            }
        }

        if (sprites.Count > 0)
        {
            onLoaded(sprites, delays);
        }
        else
        {
            DestroySpritesAndTextures(sprites);
        }
    }

    public static bool TryLoadGif(
        byte[] fileData,
        string imagePath,
        bool applyRoundCorners,
        out List<Sprite> sprites,
        out List<float> delays)
    {
        sprites = new List<Sprite>();
        delays = new List<float>();

        try
        {
            using MemoryStream ms = new(fileData);
            using BinaryReader br = new(ms);
            List<GifFrameData> frames = GifDecoder.Decode(br);
            if (frames.Count == 0) return false;

            sprites = new List<Sprite>(frames.Count);
            delays = new List<float>(frames.Count);

            for (int i = 0; i < frames.Count; i++)
            {
                if (!TryAppendFrame(frames[i], applyRoundCorners, sprites, delays, imagePath))
                {
                    DestroySpritesAndTextures(sprites);
                    sprites.Clear();
                    delays.Clear();
                    return false;
                }
            }

            return sprites.Count > 0;
        }
        catch (Exception ex)
        {
            DestroySpritesAndTextures(sprites);
            sprites.Clear();
            delays.Clear();
            Plugin.Log.Error($"[GifSpriteFactory] Failed to load GIF {Path.GetFileName(imagePath)}: {ex.Message}");
            return false;
        }
    }

    private static bool TryAppendFrame(
        GifFrameData frameData,
        bool applyRoundCorners,
        List<Sprite> sprites,
        List<float> delays,
        string imagePath)
    {
        try
        {
            if (frameData.Width <= 0 || frameData.Height <= 0 || frameData.Pixels == null || frameData.Pixels.Length < frameData.Width * frameData.Height)
            {
                return false;
            }

            Texture2D tex = SplashImageLoader.CreateTexture(frameData.Width, frameData.Height);
            tex.SetPixels32(frameData.Pixels);
            tex.Apply(false, false);

            Sprite sprite = SplashImageLoader.BuildSpriteFromTexture(tex, applyRoundCorners);
            sprites.Add(sprite);
            delays.Add(frameData.Delay > 0f ? frameData.Delay : 0.1f);
            return true;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[GifSpriteFactory] Failed to build GIF sprite {Path.GetFileName(imagePath)}: {ex.Message}");
            return false;
        }
    }

    private static void DestroySpritesAndTextures(List<Sprite> sprites)
    {
        HashSet<Texture2D> texturesToDestroy = new();

        for (int i = 0; i < sprites.Count; i++)
        {
            Sprite sprite = sprites[i];
            if (sprite == null) continue;

            if (sprite.texture != null)
            {
                texturesToDestroy.Add(sprite.texture);
            }

            UnityEngine.Object.Destroy(sprite);
        }

        foreach (Texture2D tex in texturesToDestroy)
        {
            if (tex != null)
            {
                UnityEngine.Object.Destroy(tex);
            }
        }
    }
}