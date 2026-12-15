using System;
using UnityEngine;

namespace FCSplash.Utils.Gifs;

public struct GifFrameData
{
    public int Width;
    public int Height;
    public Color32[] Pixels;
    public float Delay;

    public GifFrameData(int width, int height, Color32[] pixels, float delay)
    {
        Width = width;
        Height = height;
        Pixels = pixels ?? Array.Empty<Color32>();
        Delay = delay;
    }
}