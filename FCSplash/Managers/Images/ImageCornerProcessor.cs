using UnityEngine;

namespace FCSplash.Managers.Images;

public static class ImageCornerProcessor
{
    public static void ApplyRoundedCorners(Color32[] pixels, int width, int height, float radiusRatio = 0.12f)
    {
        float radius = Mathf.Min(width, height) * radiusRatio;
        if (radius <= 0f) return;

        float radiusSq = radius * radius;
        float leftCenterX = radius;
        float rightCenterX = width - radius;
        float bottomCenterY = radius;
        float topCenterY = height - radius;

        for (int y = 0; y < height; y++)
        {
            bool inBottom = y < radius;
            bool inTop = y > height - radius;
            if (!inBottom && !inTop) continue;

            float cy = inBottom ? bottomCenterY : topCenterY;
            float dy = y - cy;
            float dySq = dy * dy;

            for (int x = 0; x < width; x++)
            {
                bool inLeft = x < radius;
                bool inRight = x > width - radius;
                if (!inLeft && !inRight) continue;

                float cx = inLeft ? leftCenterX : rightCenterX;
                float dx = x - cx;
                float distSq = dx * dx + dySq;

                if (distSq > radiusSq)
                {
                    float distance = Mathf.Sqrt(distSq);
                    int index = (height - 1 - y) * width + x;
                    Color32 original = pixels[index];
                    float alphaFactor = Mathf.Clamp01(radius + 1f - distance);
                    original.a = (byte)(original.a * alphaFactor);
                    pixels[index] = original;
                }
            }
        }
    }
}