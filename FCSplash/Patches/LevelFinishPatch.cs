using System.Collections;
using System.Reflection;
using FCSplash.Configuration;
using FCSplash.Managers;
using FCSplash.Replays;
using FCSplash.Utils;
using HarmonyLib;
using UnityEngine;

namespace FCSplash.Patches;

[HarmonyPatch(typeof(StandardLevelFinishedController), "StartLevelFinished")]
public class LevelFinishPatch
{
    private static bool _isDelayedRunning;
    private static bool _isDelayWaiting;
    private static int _delayGeneration;
    private static Coroutine? _activeDelayRoutine;
    private static readonly MethodInfo? StartLevelFinishedMethod =
        AccessTools.Method(typeof(StandardLevelFinishedController), "StartLevelFinished");

    public static bool IsDelayInProgress => _isDelayWaiting || _isDelayedRunning;

    public static void CancelPendingDelay()
    {
        _delayGeneration++;
        if (_activeDelayRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_activeDelayRoutine);
            _activeDelayRoutine = null;
        }
        _isDelayedRunning = false;
        _isDelayWaiting = false;
    }

    public static bool Prefix(StandardLevelFinishedController __instance)
    {
        if (_isDelayedRunning || !PluginConfig.Instance.General.EnableMod)
        {
            return true;
        }

        if (PluginConfig.Instance.General.DisableInReplays && BeatLeaderReplayDetector.IsBeatLeaderReplayActive())
        {
            return true;
        }

        if (FcTrackerManager.Instance == null || !FcTrackerManager.Instance.HasTriggeredFc)
        {
            return true;
        }

        float delay = PluginConfig.Instance.General.LevelFinishDelay;
        if (delay <= 0f)
        {
            return true;
        }

        CancelPendingDelay();

        int generation = _delayGeneration;
        _isDelayWaiting = true;
        _activeDelayRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
            DelayedLevelFinishRoutine(__instance, delay, generation));
        return false;
    }

    private static IEnumerator DelayedLevelFinishRoutine(
        StandardLevelFinishedController? instance,
        float delay,
        int generation)
    {
        try
        {
            yield return new WaitForSecondsRealtime(delay);
            if (generation != _delayGeneration)
            {
                yield break;
            }

            _isDelayWaiting = false;

            if (instance == null || !instance.isActiveAndEnabled || StartLevelFinishedMethod == null)
            {
                yield break;
            }

            if (FcTrackerManager.Instance == null || !FcTrackerManager.Instance.HasTriggeredFc)
            {
                yield break;
            }

            _isDelayedRunning = true;
            try
            {
                StartLevelFinishedMethod.Invoke(instance, null);
            }
            finally
            {
                _isDelayedRunning = false;
            }
        }
        finally
        {
            if (generation == _delayGeneration)
            {
                _activeDelayRoutine = null;
            }
        }
    }
}