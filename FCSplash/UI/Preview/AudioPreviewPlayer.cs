using System;
using System.Collections;
using System.IO;
using FCSplash.Configuration;
using FCSplash.Utils;
using FCSplash.Utils.Helpers;
using UnityEngine;
using UnityEngine.Networking;

namespace FCSplash.UI.Preview;

internal static class AudioPreviewPlayer
{
    private static AudioSource? _previewAudioSource;
    private static AudioClip? _activePreviewClip;
    private static Coroutine? _activeAudioLoadRoutine;
    private static Coroutine? _audioClipCleanupRoutine;

    public static void Play(string filePath)
    {
        StopLoadRoutine();
        StopClipCleanupRoutine();
        ReleaseActiveClip();

        if (string.IsNullOrWhiteSpace(filePath)) return;

        _activeAudioLoadRoutine = SharedCoroutineStarter.Instance.StartCoroutine(LoadAndPlayRoutine(filePath));
    }

    public static void Stop()
    {
        StopLoadRoutine();
        StopClipCleanupRoutine();

        if (_previewAudioSource != null)
        {
            _previewAudioSource.Stop();
            _previewAudioSource.clip = null;
        }

        ReleaseActiveClip();
    }

    public static void Cleanup()
    {
        Stop();

        if (_previewAudioSource != null)
        {
            if (_previewAudioSource.gameObject != null)
            {
                UnityEngine.Object.Destroy(_previewAudioSource.gameObject);
            }

            _previewAudioSource = null;
        }
    }

    private static void StopLoadRoutine()
    {
        if (_activeAudioLoadRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_activeAudioLoadRoutine);
            _activeAudioLoadRoutine = null;
        }
    }

    private static void StopClipCleanupRoutine()
    {
        if (_audioClipCleanupRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_audioClipCleanupRoutine);
            _audioClipCleanupRoutine = null;
        }
    }

    private static void ReleaseActiveClip()
    {
        if (_previewAudioSource != null && _previewAudioSource.clip == _activePreviewClip)
        {
            _previewAudioSource.clip = null;
        }

        if (_activePreviewClip != null)
        {
            UnityEngine.Object.Destroy(_activePreviewClip);
            _activePreviewClip = null;
        }
    }

    private static IEnumerator DestroyClipAfterPlaybackRoutine(AudioClip clip, float waitSeconds)
    {
        try
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, waitSeconds));

            if (_activePreviewClip == clip)
            {
                ReleaseActiveClip();
            }
            else if (clip != null)
            {
                UnityEngine.Object.Destroy(clip);
            }
        }
        finally
        {
            _audioClipCleanupRoutine = null;
        }
    }

    private static void EnsureAudioSource()
    {
        if (_previewAudioSource != null) return;

        GameObject audioObj = new("FCSplash_AudioPreview");
        UnityEngine.Object.DontDestroyOnLoad(audioObj);

        _previewAudioSource = audioObj.AddComponent<AudioSource>();
        _previewAudioSource.spatialBlend = 0f;
        _previewAudioSource.spatialize = false;
        _previewAudioSource.dopplerLevel = 0f;
        _previewAudioSource.ignoreListenerPause = true;
        _previewAudioSource.playOnAwake = false;
    }

    private static IEnumerator LoadAndPlayRoutine(string path)
    {
        try
        {
            string cleanPath = path.StartsWith("file://", StringComparison.OrdinalIgnoreCase)
                ? path.Substring("file://".Length)
                : path;

            if (string.IsNullOrEmpty(cleanPath) || !File.Exists(cleanPath)) yield break;

            AudioType audioType = AudioMediaHelper.GetAudioType(cleanPath);
            string uri = AudioMediaHelper.ToFileUri(cleanPath);
            using UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(uri, audioType);
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Plugin.Log.Error($"[FCSplash] Failed to load audio preview: {www.error}");
                yield break;
            }

            AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
            if (clip == null) yield break;

            EnsureAudioSource();
            if (_previewAudioSource == null) yield break;

            if (_activePreviewClip != null && _activePreviewClip != clip)
            {
                ReleaseActiveClip();
            }

            _activePreviewClip = clip;

            float targetVolume = Mathf.Clamp01(PluginConfig.Instance.Audio.AudioVolume / 100f);
            _previewAudioSource.Stop();
            _previewAudioSource.clip = clip;
            _previewAudioSource.volume = targetVolume;
            _previewAudioSource.Play();

            _audioClipCleanupRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
                DestroyClipAfterPlaybackRoutine(clip, clip.length + 0.25f));
        }
        finally
        {
            _activeAudioLoadRoutine = null;
        }
    }
}