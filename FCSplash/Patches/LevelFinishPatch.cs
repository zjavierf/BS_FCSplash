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

    private static bool ShouldDelayLevelFinish()
    {
        var general = PluginConfig.Instance.General;
        if (!general.EnableMod)
        {
            return false;
        }

        if (general.DisableInReplays && BeatLeaderReplayDetector.IsBeatLeaderReplayActive())
        {
            return false;
        }

        FcTrackerManager? tracker = FcTrackerManager.Instance;
        if (tracker == null)
        {
            return false;
        }

        return tracker.HasTriggeredSplash || (general.ShowAtLastNoteWithoutFc && !tracker.IsCurrentRunFc);
    }

    public static bool Prefix(StandardLevelFinishedController __instance)
    {
        if (__instance == null || _isDelayedRunning || !ShouldDelayLevelFinish())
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
            if (generation != _delayGeneration || !ShouldDelayLevelFinish())
            {
                yield break;
            }

            _isDelayWaiting = false;

            if (instance == null || !instance.isActiveAndEnabled || StartLevelFinishedMethod == null)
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