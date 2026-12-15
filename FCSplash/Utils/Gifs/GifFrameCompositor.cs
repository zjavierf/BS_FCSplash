using System;
using UnityEngine;

namespace FCSplash.Utils.Gifs;

internal static class GifFrameCompositor
{
    private static readonly Color32 TransparentColor = new(0, 0, 0, 0);

    public static void BlitFrame(
        byte[] indexedPixels,
        int decodedLength,
        Color32[] screenPixels,
        int logicalWidth,
        int logicalHeight,
        ushort xPos,
        ushort yPos,
        ushort width,
        ushort height,
        bool interlace,
        bool hasTransparent,
        int transparentIndex,
        Color32[] currentCt)
    {
        int rix = 0;
        int pass = 1;
        int inc = 8;
        int line = 0;
        int maxX = Math.Min(xPos + width, logicalWidth);

        for (int y = 0; y < height; y++)
        {
            int drawY = y;
            if (interlace)
            {
                if (line >= height)
                {
                    pass++;
                    if (pass == 2) { line = 4; inc = 8; }
                    else if (pass == 3) { line = 2; inc = 4; }
                    else if (pass == 4) { line = 1; inc = 2; }
                }
                drawY = line;
                line += inc;
            }

            int destY = drawY + yPos;
            if (destY < logicalHeight)
            {
                int destRowOffset = destY * logicalWidth;
                for (int x = 0; x < width; x++)
                {
                    int destX = x + xPos;
                    if (destX < maxX && rix < decodedLength)
                    {
                        int colorIdx = indexedPixels[rix];
                        bool isTrans = hasTransparent && colorIdx == transparentIndex;
                        if (!isTrans && colorIdx < currentCt.Length)
                        {
                            screenPixels[destRowOffset + destX] = currentCt[colorIdx];
                        }
                    }
                    rix++;
                }
            }
            else
            {
                rix += width;
            }
        }
    }

    public static void FlipVerticallyInto(Color32[] screenPixels, Color32[] destination, int logicalWidth, int logicalHeight)
    {
        for (int r = 0; r < logicalHeight; r++)
        {
            int sourceRow = logicalHeight - 1 - r;
            Array.Copy(screenPixels, sourceRow * logicalWidth, destination, r * logicalWidth, logicalWidth);
        }
    }

    public static void ApplyDisposal(
        int disposalMethod,
        Color32[] screenPixels,
        Color32[]? prevScreenPixels,
        int logicalWidth,
        int logicalHeight,
        ushort xPos,
        ushort yPos,
        ushort width,
        ushort height)
    {
        if (disposalMethod == 2)
        {
            int maxX = Math.Min(xPos + width, logicalWidth);
            int maxY = Math.Min(yPos + height, logicalHeight);
            for (int y = yPos; y < maxY; y++)
            {
                int rowOffset = y * logicalWidth;
                for (int x = xPos; x < maxX; x++)
                {
                    screenPixels[rowOffset + x] = TransparentColor;
                }
            }
        }
        else if (disposalMethod == 3 && prevScreenPixels != null)
        {
            Array.Copy(prevScreenPixels, screenPixels, screenPixels.Length);
        }
    }
}