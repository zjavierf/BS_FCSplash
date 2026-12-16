using System;
using System.Collections.Generic;
using FCSplash.Configuration;
using FCSplash.Managers.Spawning;
using FCSplash.Patches;
using FCSplash.Replays;
using FCSplash.Utils;
using UnityEngine;
using Zenject;

namespace FCSplash.Managers;

public class FcTrackerManager : IInitializable, IDisposable, ITickable
{
    private readonly BeatmapObjectManager _beatmapObjectManager;
    private readonly IReadonlyBeatmapData _beatmapData;
    private readonly ComboController _comboController;
    private readonly SplashEffectsManager _effectsManager = new();

    private readonly HashSet<NoteData> _remainingNotes = new();
    private Coroutine? _poolWarmRoutine;
    private bool _isFullCombo = true;
    private bool _hasTriggeredSplash;
    private float _lastNoteTime;

    public static FcTrackerManager? Instance { get; private set; }
    public bool HasTriggeredSplash => _hasTriggeredSplash;
    public bool HasTriggeredFc => _hasTriggeredSplash && _isFullCombo;
    public bool IsCurrentRunFc => _isFullCombo;

    [Inject]
    public FcTrackerManager(
        BeatmapObjectManager beatmapObjectManager,
        IReadonlyBeatmapData beatmapData,
        ComboController comboController)
    {
        _beatmapObjectManager = beatmapObjectManager;
        _beatmapData = beatmapData;
        _comboController = comboController;
    }

    public void Initialize()
    {
        Instance = this;

        LevelFinishPatch.CancelPendingDelay();
        _remainingNotes.Clear();
        _isFullCombo = true;
        _hasTriggeredSplash = false;
        _lastNoteTime = 0f;

        if (!PluginConfig.Instance.General.EnableMod)
        {
            return;
        }

        foreach (NoteData noteData in _beatmapData.GetBeatmapDataItems<NoteData>(0))
        {
            if (!IsTargetNote(noteData))
            {
                continue;
            }

            _remainingNotes.Add(noteData);
            if (noteData.time > _lastNoteTime)
            {
                _lastNoteTime = noteData.time;
            }
        }

        if (_remainingNotes.Count == 0)
        {
            return;
        }

        if (!SplashPool.HasCoreComponents && _poolWarmRoutine == null)
        {
            _poolWarmRoutine = SharedCoroutineStarter.Instance.StartCoroutine(WarmPoolTrackedRoutine());
        }

        _comboController.comboBreakingEventHappenedEvent += OnComboBroken;
        _beatmapObjectManager.noteWasCutEvent += OnNoteWasCut;
        _beatmapObjectManager.noteWasMissedEvent += OnNoteWasMissed;
    }

    public void Tick()
    {
        if (!PluginConfig.Instance.General.EnableMod)
        {
            if (SplashPool.PooledCanvas != null && SplashPool.PooledCanvas.activeSelf)
            {
                SplashSpawner.HidePooledDisplay();
                _effectsManager.Cleanup();
            }
            return;
        }

        _effectsManager.TickEffects();
    }

    public void Dispose()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (_poolWarmRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_poolWarmRoutine);
            _poolWarmRoutine = null;
        }

        LevelFinishPatch.CancelPendingDelay();

        if (_comboController != null)
        {
            _comboController.comboBreakingEventHappenedEvent -= OnComboBroken;
        }

        if (_beatmapObjectManager != null)
        {
            _beatmapObjectManager.noteWasCutEvent -= OnNoteWasCut;
            _beatmapObjectManager.noteWasMissedEvent -= OnNoteWasMissed;
        }

        _remainingNotes.Clear();
        _effectsManager.Cleanup();
        SplashSpawner.HidePooledDisplay();
    }
    
    private System.Collections.IEnumerator WarmPoolTrackedRoutine()
    {
        try
        {
            yield return SplashSpawner.WarmPoolRoutine();
        }
        finally
        {
            _poolWarmRoutine = null;
        }
    }

    private static bool IsTargetNote(NoteData? noteData)
    {
        if (noteData == null)
        {
            return false;
        }

        if (noteData.gameplayType == NoteData.GameplayType.Bomb ||
            noteData.scoringType == NoteData.ScoringType.Ignore)
        {
            return false;
        }

        return noteData.gameplayType == NoteData.GameplayType.Normal ||
               noteData.gameplayType == NoteData.GameplayType.BurstSliderHead ||
               noteData.gameplayType == NoteData.GameplayType.BurstSliderElement;
    }

    private void BreakCombo()
    {
        _isFullCombo = false;
    }

    private void OnComboBroken()
    {
        BreakCombo();
    }

    private void TryTriggerOnLastNote()
    {
        if (!PluginConfig.Instance.General.EnableMod)
        {
            SplashSpawner.HidePooledDisplay();
            return;
        }

        if (_hasTriggeredSplash || _remainingNotes.Count > 0)
        {
            return;
        }

        bool allowWithoutFc = PluginConfig.Instance.General.ShowAtLastNoteWithoutFc;
        if (!_isFullCombo && !allowWithoutFc)
        {
            return;
        }

        if (PluginConfig.Instance.General.DisableInReplays && BeatLeaderReplayDetector.IsBeatLeaderReplayActive())
        {
            return;
        }

        _hasTriggeredSplash = true;
        GameObject? splashCanvasObj = SplashSpawner.SpawnDisplay();
        if (splashCanvasObj != null)
        {
            if (!splashCanvasObj.activeSelf)
            {
                splashCanvasObj.SetActive(true);
            }

            Canvas? canvas = splashCanvasObj.GetComponent<Canvas>();
            string camName = canvas?.worldCamera != null ? canvas.worldCamera.name : "null";
            Plugin.Log.Info(
                $"[FcTrackerManager] Spawned splash (FC={_isFullCombo}, NoFcMode={allowWithoutFc}). Active={splashCanvasObj.activeInHierarchy}, Camera={camName}, Pos={splashCanvasObj.transform.position}");
        }
        else
        {
            Plugin.Log.Warn("[FcTrackerManager] SpawnDisplay returned null on last note.");
        }

        _effectsManager.TriggerConfiguredEffects(splashCanvasObj);
    }

    private void OnNoteWasMissed(NoteController noteController)
    {
        if (!PluginConfig.Instance.General.EnableMod)
        {
            return;
        }

        NoteData? noteData = noteController?.noteData;
        if (!IsTargetNote(noteData))
        {
            return;
        }

        _remainingNotes.Remove(noteData!);
        BreakCombo();
        TryTriggerOnLastNote();
    }

    private void OnNoteWasCut(NoteController noteController, in NoteCutInfo noteCutInfo)
    {
        if (!PluginConfig.Instance.General.EnableMod)
        {
            SplashSpawner.HidePooledDisplay();
            return;
        }

        NoteData? noteData = noteController?.noteData;
        if (!IsTargetNote(noteData))
        {
            return;
        }

        _remainingNotes.Remove(noteData!);

        if (!noteCutInfo.allIsOK)
        {
            BreakCombo();
        }

        TryTriggerOnLastNote();
    }
}