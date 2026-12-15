using System;
using System.IO;
using UnityEngine;

namespace FCSplash.Utils.Gifs;

internal static class GifLzwDecoder
{
    public static Color32[] ReadColorTable(BinaryReader br, int size)
    {
        Color32[] table = new Color32[size];
        for (int i = 0; i < size; i++)
        {
            table[i] = new Color32(br.ReadByte(), br.ReadByte(), br.ReadByte(), 255);
        }
        return table;
    }

    public static byte[] ReadDataBlocks(BinaryReader br)
    {
        using MemoryStream ms = new();
        byte[] buffer = new byte[255];
        while (true)
        {
            byte blockSize = br.ReadByte();
            if (blockSize == 0) break;
            int read = br.Read(buffer, 0, blockSize);
            if (read > 0)
            {
                ms.Write(buffer, 0, read);
            }
        }
        return ms.ToArray();
    }

    public static void SkipBlocks(BinaryReader br)
    {
        byte[] buffer = new byte[255];
        while (true)
        {
            byte blockSize = br.ReadByte();
            if (blockSize == 0) break;
            br.Read(buffer, 0, blockSize);
        }
    }

    public static int DecodeInto(
        byte[] compressed,
        int minCodeSize,
        int capacity,
        byte[] pixels,
        int[] prefix,
        byte[] suffix,
        byte[] pixelStack)
    {
        Array.Clear(pixels, 0, capacity);

        int clearCode = 1 << minCodeSize;
        int eoiCode = clearCode + 1;
        int codeSize = minCodeSize + 1;
        int available = clearCode + 2;
        int oldCode = -1;

        for (int i = 0; i < clearCode; i++)
        {
            prefix[i] = -1;
            suffix[i] = (byte)i;
        }

        int top = 0, bi = 0, pi = 0, bits = 0, datum = 0;

        for (int i = 0; i < capacity;)
        {
            if (top == 0)
            {
                if (bits < codeSize)
                {
                    if (bi >= compressed.Length) break;
                    datum += compressed[bi++] << bits;
                    bits += 8;
                    continue;
                }

                int code = datum & ((1 << codeSize) - 1);
                datum >>= codeSize;
                bits -= codeSize;

                if (code > available || code == eoiCode) break;

                if (code == clearCode)
                {
                    codeSize = minCodeSize + 1;
                    available = clearCode + 2;
                    oldCode = -1;
                    continue;
                }

                if (oldCode == -1)
                {
                    pixelStack[top++] = suffix[code];
                    oldCode = code;
                    continue;
                }

                int inCode = code;
                if (code == available)
                {
                    pixelStack[top++] = suffix[oldCode];
                    code = oldCode;
                }

                while (code > clearCode)
                {
                    pixelStack[top++] = suffix[code];
                    code = prefix[code];
                }

                byte first = suffix[code];
                pixelStack[top++] = first;

                if (available < 4096)
                {
                    prefix[available] = oldCode;
                    suffix[available] = first;
                    available++;
                    if ((available & ((1 << codeSize) - 1)) == 0 && available < 4096)
                    {
                        codeSize++;
                    }
                }

                oldCode = inCode;
            }

            top--;
            pixels[pi++] = pixelStack[top];
            i++;
        }

        return pi;
    }
}