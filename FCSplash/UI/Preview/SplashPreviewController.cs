using System.Collections;
using FCSplash.Configuration;
using FCSplash.Managers;
using FCSplash.Managers.Images;
using FCSplash.Managers.Spawning;
using FCSplash.Utils;
using UnityEngine;

namespace FCSplash.UI.Preview;

public sealed class SplashPreviewController
{
    private readonly SplashEffectsManager _effectsManager;

    private GameObject? _previewSplashObj;
    private Coroutine? _previewSpawnRoutine;
    private Coroutine? _previewDespawnRoutine;

    public SplashPreviewController(SplashEffectsManager effectsManager)
    {
        _effectsManager = effectsManager;
    }

    public void SchedulePreview(Component? hostComponent, float delay)
    {
        StopSplashPreview();

        if (hostComponent == null || !PluginConfig.Instance.General.EnableMod)
        {
            return;
        }

        _previewSpawnRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
            SpawnPreviewWithDelay(hostComponent, delay));
    }

    public void SpawnSplashPreview(Component? hostComponent = null)
    {
        StopSplashPreview();

        if (!PluginConfig.Instance.General.EnableMod)
        {
            return;
        }

        if (SplashImageCache.IsReloading)
        {
            _previewSpawnRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
                WaitForImageReloadAndSpawnRoutine(hostComponent));
            return;
        }

        TriggerPreviewDisplay();
    }

    public void StopSplashPreview()
    {
        if (_previewSpawnRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_previewSpawnRoutine);
            _previewSpawnRoutine = null;
        }

        if (_previewDespawnRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_previewDespawnRoutine);
            _previewDespawnRoutine = null;
        }

        if (_previewSplashObj != null)
        {
            SplashPool.HidePooledDisplay();
            _previewSplashObj = null;
        }

        _effectsManager.Cleanup();
    }

    public void CleanupInstance()
    {
        StopSplashPreview();
        _effectsManager.Cleanup();
    }

    public static void PlayAudioPreview(string filePath) => AudioPreviewPlayer.Play(filePath);

    public static void StopAudioPreview() => AudioPreviewPlayer.Stop();

    public static void Cleanup() => AudioPreviewPlayer.Cleanup();

    private void TriggerPreviewDisplay()
    {
        _previewSplashObj = SplashSpawner.SpawnDisplay();
        _effectsManager.TriggerConfiguredEffects(_previewSplashObj);
        _previewDespawnRoutine = SharedCoroutineStarter.Instance.StartCoroutine(DespawnPreviewAfterDelay(5f));
    }

    private IEnumerator SpawnPreviewWithDelay(Component hostComponent, float delay)
    {
        try
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));

            if (hostComponent != null && PluginConfig.Instance.General.EnableMod && hostComponent.gameObject.activeInHierarchy)
            {
                TriggerPreviewDisplay();
            }
        }
        finally
        {
            _previewSpawnRoutine = null;
        }
    }

    private IEnumerator WaitForImageReloadAndSpawnRoutine(Component? hostComponent)
    {
        try
        {
            while (SplashImageCache.IsReloading)
            {
                yield return null;
            }

            bool canSpawn = PluginConfig.Instance.General.EnableMod &&
                            (hostComponent == null || hostComponent.gameObject.activeInHierarchy);

            if (canSpawn)
            {
                TriggerPreviewDisplay();
            }
        }
        finally
        {
            _previewSpawnRoutine = null;
        }
    }

    private IEnumerator DespawnPreviewAfterDelay(float delay)
    {
        try
        {
            yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));
            if (_previewSplashObj != null)
            {
                _previewSplashObj.SetActive(false);
                _previewSplashObj = null;
            }
        }
        finally
        {
            _previewDespawnRoutine = null;
        }
    }
}