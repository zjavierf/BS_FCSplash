using System.Collections;
using FCSplash.Configuration;
using FCSplash.Managers.Animation;
using FCSplash.Managers.Spawning;
using FCSplash.Utils;
using UnityEngine;

namespace FCSplash.Managers;

public class SplashEffectsManager
{
    private readonly SplashVisualEffects _fireworkEffects = new();
    private Coroutine? _pendingFireworkRoutine;

    public void TriggerConfiguredEffects(GameObject? splashObj)
    {
        CancelPendingFirework();

        if (splashObj == null || !PluginConfig.Instance.General.EnableMod) return;

        if (PluginConfig.Instance.Particles.EnableFireworks)
        {
            _pendingFireworkRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
                WaitUntilFullyUpAndFireRoutine(splashObj));
        }

        if (PluginConfig.Instance.Audio.EnableAudio)
        {
            Plugin.AudioManager?.PlaySound();
        }
    }

    public void TickEffects() => _fireworkEffects.UpdatePool();

    public void Cleanup()
    {
        CancelPendingFirework();
        _fireworkEffects.CleanupPool();
    }
    
    private void CancelPendingFirework()
    {
        if (_pendingFireworkRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_pendingFireworkRoutine);
            _pendingFireworkRoutine = null;
        }
    }

    private IEnumerator WaitUntilFullyUpAndFireRoutine(GameObject splashObj)
    {
        try
        {
            SplashAnimator? animator = SplashPool.PooledAnimator;
            float fallbackWait = Mathf.Max(0.05f, PluginConfig.Instance.Animation.AnimationDuration);
            float deadline = Time.realtimeSinceStartup + fallbackWait + 0.5f;

            while (animator != null && !animator.IsAnimationComplete && Time.realtimeSinceStartup < deadline)
            {
                if (splashObj == null || !splashObj.activeInHierarchy || !PluginConfig.Instance.General.EnableMod)
                {
                    yield break;
                }

                yield return new WaitForSecondsRealtime(0.05f);
            }

            if (splashObj != null &&
                splashObj.activeInHierarchy &&
                PluginConfig.Instance.General.EnableMod &&
                PluginConfig.Instance.Particles.EnableFireworks)
            {
                _fireworkEffects.TriggerFireworkEffect(splashObj.transform.position);
            }
        }
        finally
        {
            _pendingFireworkRoutine = null;
        }
    }
}