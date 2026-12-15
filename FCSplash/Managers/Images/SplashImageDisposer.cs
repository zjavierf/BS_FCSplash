using System.Collections.Generic;
using UnityEngine;

namespace FCSplash.Managers.Images;

internal static class SplashImageDisposer
{
    private static readonly HashSet<Texture2D> TexturesToDestroy = new();

    public static void DestroyLibrary(Dictionary<string, List<Sprite>> library)
    {
        TexturesToDestroy.Clear();

        foreach (List<Sprite> sprites in library.Values)
        {
            for (int i = 0; i < sprites.Count; i++)
            {
                Sprite sprite = sprites[i];
                if (sprite == null) continue;

                if (sprite.texture != null)
                {
                    TexturesToDestroy.Add(sprite.texture);
                }

                Object.Destroy(sprite);
            }
        }

        foreach (Texture2D tex in TexturesToDestroy)
        {
            if (tex != null)
            {
                Object.Destroy(tex);
            }
        }

        TexturesToDestroy.Clear();
        library.Clear();
    }

    public static void DestroyMaterial(ref Material? material)
    {
        if (material != null)
        {
            Object.Destroy(material);
            material = null;
        }
    }
}