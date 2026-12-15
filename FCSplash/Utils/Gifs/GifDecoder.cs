using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FCSplash.Utils.Gifs;

public static class GifDecoder
{
    public static List<GifFrameData> Decode(BinaryReader br)
    {
        var frames = new List<GifFrameData>();
        string sig = new(br.ReadChars(6));
        if (!sig.StartsWith("GIF")) return frames;

        ushort logicalWidth = br.ReadUInt16();
        ushort logicalHeight = br.ReadUInt16();
        if (logicalWidth == 0 || logicalHeight == 0) return frames;

        byte packedFields = br.ReadByte();
        br.ReadByte();
        br.ReadByte();

        bool hasGlobalCt = (packedFields & 0x80) != 0;
        int globalCtSize = 2 << (packedFields & 0x07);
        Color32[] globalCt = hasGlobalCt ? GifLzwDecoder.ReadColorTable(br, globalCtSize) : Array.Empty<Color32>();

        Color32[] currentCt = globalCt;
        int frameDelay = 10;
        int transparentIndex = -1;
        bool hasTransparent = false;
        int disposalMethod = 0;

        int pixelCount = logicalWidth * logicalHeight;
        Color32[]? prevScreenPixels = null;
        Color32[] screenPixels = new Color32[pixelCount];

        int[] lzwPrefix = new int[4096];
        byte[] lzwSuffix = new byte[4096];
        byte[] lzwPixelStack = new byte[4096];
        byte[] lzwIndexedPixels = Array.Empty<byte>();

        while (br.BaseStream.Position < br.BaseStream.Length)
        {
            byte introducer = br.ReadByte();
            if (introducer == 0x3B) break;

            if (introducer == 0x21)
            {
                byte label = br.ReadByte();
                if (label == 0xF9)
                {
                    br.ReadByte();
                    byte gceFlags = br.ReadByte();
                    disposalMethod = (gceFlags >> 2) & 0x07;
                    hasTransparent = (gceFlags & 1) != 0;
                    ushort delayTime = br.ReadUInt16();
                    frameDelay = delayTime == 0 ? 10 : delayTime;
                    transparentIndex = br.ReadByte();
                    br.ReadByte();
                }
                else
                {
                    GifLzwDecoder.SkipBlocks(br);
                }
            }
            else if (introducer == 0x2C)
            {
                ushort xPos = br.ReadUInt16();
                ushort yPos = br.ReadUInt16();
                ushort width = br.ReadUInt16();
                ushort height = br.ReadUInt16();
                byte imgPacked = br.ReadByte();

                bool hasLocalCt = (imgPacked & 0x80) != 0;
                bool interlace = (imgPacked & 0x40) != 0;
                int localCtSize = 2 << (imgPacked & 0x07);
                if (hasLocalCt) currentCt = GifLzwDecoder.ReadColorTable(br, localCtSize);

                byte lzwMinCodeSize = br.ReadByte();
                byte[] lzwData = GifLzwDecoder.ReadDataBlocks(br);

                if (disposalMethod == 3)
                {
                    prevScreenPixels ??= new Color32[pixelCount];
                    Array.Copy(screenPixels, prevScreenPixels, pixelCount);
                }

                int framePixelsCapacity = Math.Max(0, width * height);
                if (lzwIndexedPixels.Length < framePixelsCapacity)
                {
                    lzwIndexedPixels = new byte[framePixelsCapacity];
                }

                int decodedLength = GifLzwDecoder.DecodeInto(
                    lzwData,
                    lzwMinCodeSize,
                    framePixelsCapacity,
                    lzwIndexedPixels,
                    lzwPrefix,
                    lzwSuffix,
                    lzwPixelStack);

                GifFrameCompositor.BlitFrame(
                    lzwIndexedPixels,
                    decodedLength,
                    screenPixels,
                    logicalWidth,
                    logicalHeight,
                    xPos,
                    yPos,
                    width,
                    height,
                    interlace,
                    hasTransparent,
                    transparentIndex,
                    currentCt);

                Color32[] flippedPixels = new Color32[pixelCount];
                GifFrameCompositor.FlipVerticallyInto(screenPixels, flippedPixels, logicalWidth, logicalHeight);

                frames.Add(new GifFrameData(
                    logicalWidth,
                    logicalHeight,
                    flippedPixels,
                    frameDelay * 0.01f));

                GifFrameCompositor.ApplyDisposal(
                    disposalMethod,
                    screenPixels,
                    prevScreenPixels,
                    logicalWidth,
                    logicalHeight,
                    xPos,
                    yPos,
                    width,
                    height);

                currentCt = globalCt;
            }
            else
            {
                break;
            }
        }

        return frames;
    }
}