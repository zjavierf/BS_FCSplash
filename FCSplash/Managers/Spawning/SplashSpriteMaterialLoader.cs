using System;
using FCSplash.Utils.Helpers;
using UnityEngine;

namespace FCSplash.Managers.Spawning;

public static class SplashSpriteMaterialLoader
{
    public static Material? LoadSpriteMaterial()
    {
        AssetBundle? bundle = null;
        try
        {
            string? bundleResource = EmbeddedResourceHelper.FindResourceNameEndingWith("sprite.assetbundle");
            byte[]? bundleBytes = bundleResource != null
                ? EmbeddedResourceHelper.ReadResourceBytes(bundleResource)
                : null;

            if (bundleBytes == null || bundleBytes.Length == 0)
            {
                return null;
            }

            bundle = AssetBundle.LoadFromMemory(bundleBytes);
            if (bundle == null)
            {
                return null;
            }

            GameObject? spriteObj = bundle.LoadAsset<GameObject>("_Sprite");
            Renderer? renderer = spriteObj != null ? spriteObj.GetComponent<Renderer>() : null;
            return renderer?.sharedMaterial != null ? new Material(renderer.sharedMaterial) : null;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[SplashSpriteMaterialLoader] Error loading asset bundle material: {ex.Message}");
            return null;
        }
        finally
        {
            bundle?.Unload(false);
        }
    }
}