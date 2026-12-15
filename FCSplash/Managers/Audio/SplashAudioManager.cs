using System;
using System.Collections;
using FCSplash.Configuration;
using FCSplash.Managers.Audio;
using FCSplash.Utils;
using UnityEngine;

namespace FCSplash.Managers;

public class SplashAudioManager
{
    private readonly SplashAudioClipLibrary _clipLibrary = new();
    private readonly SplashAudioSelector _selector = new();

    private AudioSource? _audioSource;

    private void EnsureAudioSource()
    {
        if (_audioSource != null) return;

        GameObject audioObj = new("FCSplash_AudioSource");
        UnityEngine.Object.DontDestroyOnLoad(audioObj);

        _audioSource = audioObj.AddComponent<AudioSource>();
        _audioSource.spatialBlend = 0f;
        _audioSource.spatialize = false;
        _audioSource.dopplerLevel = 0f;
        _audioSource.ignoreListenerPause = true;
        _audioSource.playOnAwake = false;
    }

    public void RefreshAvailableAudioFiles()
    {
        try
        {
            EnsureAudioSource();
            _clipLibrary.RefreshAvailableFiles();
            _selector.Reset();
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"SplashAudioManager: Failed to scan audio folder: {ex.Message}");
        }
    }

    public IEnumerator LoadAudioClipRoutine()
    {
        RefreshAvailableAudioFiles();
        string? chosen = _selector.PickAudioPath(_clipLibrary.AvailableAudioPaths, PluginConfig.Instance.Audio);
        if (!string.IsNullOrEmpty(chosen) && chosen != SplashAudioClipLibrary.FallbackKey)
        {
            yield return _clipLibrary.EnsureClipLoadedRoutine(chosen!);
        }
    }

    public void PlaySound()
    {
        if (!PluginConfig.Instance.General.EnableMod || !PluginConfig.Instance.Audio.EnableAudio) return;

        if (_clipLibrary.AvailableCount == 0)
        {
            RefreshAvailableAudioFiles();
        }

        if (_clipLibrary.AvailableCount == 0) return;

        EnsureAudioSource();
        if (_audioSource == null) return;

        string? chosenPath = _selector.PickAudioPath(_clipLibrary.AvailableAudioPaths, PluginConfig.Instance.Audio);
        if (string.IsNullOrEmpty(chosenPath)) return;

        float finalVolume = Mathf.Clamp01(PluginConfig.Instance.Audio.AudioVolume / 100f);

        if (_clipLibrary.TryGetCachedClip(chosenPath!, out AudioClip? clip) && clip != null)
        {
            PlayClip(clip, finalVolume);
            return;
        }

        if (chosenPath != SplashAudioClipLibrary.FallbackKey)
        {
            SharedCoroutineStarter.Instance.StartCoroutine(LoadAndPlayOnDemandRoutine(chosenPath!, finalVolume));
        }
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (_audioSource == null) return;
        _audioSource.Stop();
        _audioSource.pitch = 1f;
        _audioSource.PlayOneShot(clip, volume);
    }

    private IEnumerator LoadAndPlayOnDemandRoutine(string audioPath, float volume)
    {
        yield return _clipLibrary.EnsureClipLoadedRoutine(audioPath);

        if (!PluginConfig.Instance.General.EnableMod || !PluginConfig.Instance.Audio.EnableAudio)
        {
            yield break;
        }

        if (_clipLibrary.TryGetCachedClip(audioPath, out AudioClip? clip) && clip != null)
        {
            EnsureAudioSource();
            PlayClip(clip, Mathf.Clamp01(PluginConfig.Instance.Audio.AudioVolume / 100f));
        }
    }

    public void StopActiveAudio()
    {
        if (_audioSource != null)
        {
            _audioSource.Stop();
        }
    }

    public void Cleanup()
    {
        StopActiveAudio();

        if (_audioSource != null)
        {
            if (_audioSource.gameObject != null)
            {
                UnityEngine.Object.Destroy(_audioSource.gameObject);
            }
            _audioSource = null;
        }

        _clipLibrary.Cleanup();
        _selector.Reset();
    }
}