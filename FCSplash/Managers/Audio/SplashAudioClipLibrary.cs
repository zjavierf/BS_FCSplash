using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using FCSplash.Utils;
using FCSplash.Utils.Helpers;
using IPA.Utilities;
using UnityEngine;
using UnityEngine.Networking;

namespace FCSplash.Managers.Audio;

internal sealed class SplashAudioClipLibrary
{
    internal const string FallbackKey = "__FALLBACK__";

    private readonly Dictionary<string, AudioClip> _cachedAudioLibrary = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _availableAudioPaths = new();
    private readonly HashSet<string> _loadingPaths = new(StringComparer.OrdinalIgnoreCase);

    private AudioClip? _fallbackClip;

    public IReadOnlyList<string> AvailableAudioPaths => _availableAudioPaths;
    public int AvailableCount => _availableAudioPaths.Count;

    public void RefreshAvailableFiles()
    {
        string soundsFolder = Path.Combine(UnityGame.UserDataPath, "FCSplash", "Sounds");
        Directory.CreateDirectory(soundsFolder);

        DestroyCachedClips();
        _availableAudioPaths.Clear();

        foreach (string file in Directory.GetFiles(soundsFolder))
        {
            if (AudioMediaHelper.IsSupportedExtension(file))
            {
                _availableAudioPaths.Add(file);
            }
        }

        if (_availableAudioPaths.Count == 0)
        {
            _fallbackClip ??= WavLoader.LoadEmbeddedClip("FCSplash.Resources.Fallbacks.tick.wav");
            if (_fallbackClip != null)
            {
                _availableAudioPaths.Add(FallbackKey);
            }
        }
    }

    public bool TryGetCachedClip(string path, out AudioClip? clip)
    {
        if (path == FallbackKey)
        {
            clip = _fallbackClip;
            return clip != null;
        }

        return _cachedAudioLibrary.TryGetValue(path, out clip) && clip != null;
    }

    public IEnumerator EnsureClipLoadedRoutine(string audioPath)
    {
        if (_cachedAudioLibrary.TryGetValue(audioPath, out AudioClip? existing) && existing != null)
        {
            yield break;
        }

        if (_loadingPaths.Contains(audioPath) || !File.Exists(audioPath))
        {
            yield break;
        }

        _loadingPaths.Add(audioPath);
        try
        {
            AudioType audioType = AudioMediaHelper.GetAudioType(audioPath);
            string uri = AudioMediaHelper.ToFileUri(audioPath);

            using DownloadHandlerAudioClip handler = new(uri, audioType)
            {
                compressed = false,
                streamAudio = false
            };
            using UnityWebRequest www = new(uri, "GET", handler, null);
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                AudioClip clip = handler.audioClip;
                while (clip != null && clip.loadState == AudioDataLoadState.Loading)
                {
                    yield return null;
                }

                if (clip != null && clip.loadState == AudioDataLoadState.Loaded)
                {
                    clip.name = Path.GetFileNameWithoutExtension(audioPath);
                    _cachedAudioLibrary[audioPath] = clip;
                }
            }
            else
            {
                Plugin.Log.Error($"SplashAudioManager: Failed to load audio file {Path.GetFileName(audioPath)}: {www.error}");
            }
        }
        finally
        {
            _loadingPaths.Remove(audioPath);
        }
    }

    public void DestroyCachedClips()
    {
        foreach (AudioClip clip in _cachedAudioLibrary.Values)
        {
            if (clip != null)
            {
                UnityEngine.Object.Destroy(clip);
            }
        }
        _cachedAudioLibrary.Clear();
    }

    public void Cleanup()
    {
        _loadingPaths.Clear();
        DestroyCachedClips();

        if (_fallbackClip != null)
        {
            UnityEngine.Object.Destroy(_fallbackClip);
            _fallbackClip = null;
        }

        _availableAudioPaths.Clear();
    }
}