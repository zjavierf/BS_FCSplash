using System;
using System.IO;
using FCSplash.Utils.Helpers;
using UnityEngine;

namespace FCSplash.Utils;

public static class WavLoader
{
    public static AudioClip? LoadEmbeddedClip(string resourcePath)
    {
        if (string.IsNullOrEmpty(resourcePath)) return null;

        try
        {
            using Stream? stream = EmbeddedResourceHelper.OpenResourceStream(resourcePath);
            if (stream == null || stream.Length < 44) return null;

            using BinaryReader reader = new(stream);
            string riff = new(reader.ReadChars(4));
            reader.ReadInt32();
            string wave = new(reader.ReadChars(4));
            if (riff != "RIFF" || wave != "WAVE") return null;

            short audioFormat = 1;
            short numChannels = 0;
            int sampleRate = 0;
            short bitsPerSample = 0;
            bool foundFmt = false;
            byte[]? rawData = null;

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunkId = new(reader.ReadChars(4));
                int chunkSize = reader.ReadInt32();
                if (chunkSize < 0) return null;

                long remaining = reader.BaseStream.Length - reader.BaseStream.Position;
                int safeSize = (int)Math.Min(chunkSize, remaining);

                if (chunkId == "fmt " && safeSize >= 16)
                {
                    audioFormat = reader.ReadInt16();
                    numChannels = reader.ReadInt16();
                    sampleRate = reader.ReadInt32();
                    reader.ReadInt32();
                    reader.ReadInt16();
                    bitsPerSample = reader.ReadInt16();
                    foundFmt = true;

                    int extra = safeSize - 16;
                    if (extra > 0)
                    {
                        reader.BaseStream.Seek(extra, SeekOrigin.Current);
                    }
                }
                else if (chunkId == "data")
                {
                    rawData = reader.ReadBytes(safeSize);
                    break;
                }
                else
                {
                    reader.BaseStream.Seek(safeSize, SeekOrigin.Current);
                }
            }

            if (!foundFmt || rawData == null || numChannels <= 0 || sampleRate <= 0)
            {
                return null;
            }

            float[] floatData = ConvertBytesToFloat(rawData, audioFormat, bitsPerSample);
            if (floatData.Length == 0) return null;

            int sampleFrames = floatData.Length / numChannels;
            if (sampleFrames <= 0) return null;

            AudioClip clip = AudioClip.Create("TickSoundFallback", sampleFrames, numChannels, sampleRate, false);
            clip.SetData(floatData, 0);
            return clip;
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"WavLoader: Failed to load embedded audio clip: {ex.Message}");
            return null;
        }
    }

    private static float[] ConvertBytesToFloat(byte[] input, short audioFormat, int bitsPerSample)
    {
        if (audioFormat == 3 && bitsPerSample == 32)
        {
            int count = input.Length / 4;
            float[] floats = new float[count];
            Buffer.BlockCopy(input, 0, floats, 0, count * 4);
            return floats;
        }

        if (audioFormat != 1) return Array.Empty<float>();

        if (bitsPerSample == 8)
        {
            float[] output = new float[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                output[i] = (input[i] - 128f) / 128f;
            }
            return output;
        }

        if (bitsPerSample == 16)
        {
            int count = input.Length / 2;
            float[] output = new float[count];
            for (int i = 0; i < count; i++)
            {
                output[i] = BitConverter.ToInt16(input, i * 2) / 32768f;
            }
            return output;
        }

        if (bitsPerSample == 24)
        {
            int count = input.Length / 3;
            float[] output = new float[count];
            for (int i = 0; i < count; i++)
            {
                int idx = i * 3;
                int sample = input[idx] | (input[idx + 1] << 8) | (input[idx + 2] << 16);
                if ((sample & 0x800000) != 0)
                {
                    sample |= unchecked((int)0xFF000000);
                }
                output[i] = sample / 8388608f;
            }
            return output;
        }

        if (bitsPerSample == 32)
        {
            int count = input.Length / 4;
            float[] output = new float[count];
            for (int i = 0; i < count; i++)
            {
                output[i] = BitConverter.ToInt32(input, i * 4) / 2147483648f;
            }
            return output;
        }

        return Array.Empty<float>();
    }
}