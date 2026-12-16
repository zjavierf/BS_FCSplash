#pragma warning disable CS0649
using System.Collections.Generic;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;
using FCSplash.Configuration;
using FCSplash.Managers;
using FCSplash.Managers.Images;
using FCSplash.Managers.Spawning;
using FCSplash.UI.Navigation;
using FCSplash.UI.Preview;
using UnityEngine;
using Zenject;

namespace FCSplash.UI.ViewControllers;

[HotReload(RelativePathToLayout = @"./BSML/FcSplashSettingsViewController.bsml")]
[ViewDefinition("FCSplash.UI.BSML.FcSplashSettingsViewController.bsml")]
public class FcSplashSettingsViewController : BSMLAutomaticViewController
{
    private readonly SplashPreviewController _previewController = new(new SplashEffectsManager());
    private FcSplashFlowCoordinator? _flowCoordinator;
    private bool _isConfigDirty;

    private static PluginConfig Cfg => PluginConfig.Instance;

    [Inject]
    public void Construct(FcSplashFlowCoordinator flowCoordinator) => _flowCoordinator = flowCoordinator;

    private void MarkDirty() => _isConfigDirty = true;

    private void SaveImmediate()
    {
        _isConfigDirty = false;
        PluginConfig.Save();
    }

    private void FlushConfigIfDirty()
    {
        if (!_isConfigDirty) return;
        _isConfigDirty = false;
        PluginConfig.Save();
    }

    [UIValue("mod-enabled")]
    public bool ModEnabled
    {
        get => Cfg.General.EnableMod;
        set
        {
            Cfg.General.EnableMod = value;
            SaveImmediate();
            if (!value)
            {
                _previewController.StopSplashPreview();
                SplashSpawner.HidePooledDisplay();
                Plugin.AudioManager?.StopActiveAudio();
            }
        }
    }

    [UIValue("show-at-last-note-no-fc")]
    public bool ShowAtLastNoteWithoutFc
    {
        get => Cfg.General.ShowAtLastNoteWithoutFc;
        set
        {
            Cfg.General.ShowAtLastNoteWithoutFc = value;
            SaveImmediate();
        }
    }

    [UIValue("disable-in-replays")]
    public bool DisableInReplays
    {
        get => Cfg.General.DisableInReplays;
        set
        {
            Cfg.General.DisableInReplays = value;
            SaveImmediate();
        }
    }

    [UIValue("global-scale")]
    public float GlobalScaleMultiplier
    {
        get => Cfg.General.GlobalScaleMultiplier;
        set
        {
            Cfg.General.GlobalScaleMultiplier = Mathf.Clamp(value, 0.1f, 5f);
            MarkDirty();
        }
    }

    [UIValue("z-position")]
    public float ZPositionDistance
    {
        get => Cfg.General.ZPositionDistance;
        set
        {
            Cfg.General.ZPositionDistance = Mathf.Clamp(value, 0f, 10f);
            MarkDirty();
        }
    }

    [UIValue("post-song-wait")]
    public float LevelFinishDelay
    {
        get => Cfg.General.LevelFinishDelay;
        set
        {
            Cfg.General.LevelFinishDelay = Mathf.Clamp(value, 0f, 15f);
            MarkDirty();
        }
    }

    [UIValue("round-corners")]
    public bool EnableRoundCorners
    {
        get => Cfg.General.EnableRoundCorners;
        set
        {
            if (Cfg.General.EnableRoundCorners == value) return;
            Cfg.General.EnableRoundCorners = value;
            SaveImmediate();
            _previewController.StopSplashPreview();
            SplashSpawner.DespawnActiveDisplay();
            SplashImageCache.TriggerReloadOnToggle();
        }
    }

    [UIValue("hover-motion")]
    public bool EnableHoverMotion
    {
        get => Cfg.Animation.EnableHoverMotion;
        set
        {
            Cfg.Animation.EnableHoverMotion = value;
            SaveImmediate();
            if (!value)
            {
                SplashPool.PooledHoverMotion?.ResetPosition();
            }
        }
    }

    [UIValue("tilt-motion")]
    public bool EnableTiltMotion
    {
        get => Cfg.Animation.EnableTiltMotion;
        set
        {
            Cfg.Animation.EnableTiltMotion = value;
            SaveImmediate();
            if (!value)
            {
                SplashPool.PooledHoverMotion?.ResetTilt();
            }
        }
    }

    [UIValue("random-image")]
    public bool EnableRandomImage
    {
        get => Cfg.General.EnableRandomImage;
        set
        {
            Cfg.General.EnableRandomImage = value;
            SaveImmediate();
        }
    }

    [UIValue("enable-text")]
    public bool EnableText
    {
        get => Cfg.Text.EnableText;
        set
        {
            Cfg.Text.EnableText = value;
            SaveImmediate();
        }
    }

    [UIValue("enable-3d-text")]
    public bool Enable3DText
    {
        get => Cfg.Text.Enable3DText;
        set
        {
            Cfg.Text.Enable3DText = value;
            SaveImmediate();
        }
    }

    [UIValue("text-content")]
    public string TextContent
    {
        get => Cfg.Text.TextContent;
        set
        {
            Cfg.Text.TextContent = value;
            MarkDirty();
        }
    }

    [UIValue("enable-bold")]
    public bool EnableBold
    {
        get => Cfg.Text.EnableBold;
        set
        {
            Cfg.Text.EnableBold = value;
            SaveImmediate();
        }
    }

    [UIValue("enable-italic")]
    public bool EnableItalic
    {
        get => Cfg.Text.EnableItalic;
        set
        {
            Cfg.Text.EnableItalic = value;
            SaveImmediate();
        }
    }

    [UIValue("font-size")]
    public float FontSize
    {
        get => Cfg.Text.FontSize;
        set
        {
            Cfg.Text.FontSize = Mathf.Clamp(Mathf.RoundToInt(value), 10, 120);
            MarkDirty();
        }
    }

    [UIValue("text-color")]
    public Color TextColor
    {
        get => Cfg.Text.TextColor;
        set
        {
            Cfg.Text.TextColor = value;
            MarkDirty();
        }
    }

    [UIValue("enable-fireworks")]
    public bool EnableFireworks
    {
        get => Cfg.Particles.EnableFireworks;
        set
        {
            Cfg.Particles.EnableFireworks = value;
            SaveImmediate();
        }
    }

    [UIValue("firework-color")]
    public Color FireworkColor
    {
        get => Cfg.Particles.FireworkColor;
        set
        {
            Cfg.Particles.FireworkColor = value;
            MarkDirty();
        }
    }

    [UIValue("animation-duration")]
    public float AnimationDuration
    {
        get => Cfg.Animation.AnimationDuration;
        set
        {
            Cfg.Animation.AnimationDuration = Mathf.Clamp(value, 0.1f, 10f);
            MarkDirty();
        }
    }

    [UIValue("AnimationTypeChoices")]
    public List<object> AnimationTypeChoices =>
    [
        "Linear", "Ease In Quad", "Ease Out Quad", "Ease In Out Quad", "Ease Out Back", "Elastic", "Bounce", "Jackpot Spin"
    ];

    [UIValue("SelectedAnimationType")]
    public string SelectedAnimationType
    {
        get => Cfg.Animation.AnimationType;
        set
        {
            Cfg.Animation.AnimationType = value;
            MarkDirty();
        }
    }

    [UIValue("enable-bounciness")]
    public bool EnableBounciness
    {
        get => Cfg.Animation.EnableBounciness;
        set
        {
            Cfg.Animation.EnableBounciness = value;
            SaveImmediate();
        }
    }

    [UIValue("enable-audio")]
    public bool EnableAudio
    {
        get => Cfg.Audio.EnableAudio;
        set
        {
            Cfg.Audio.EnableAudio = value;
            SaveImmediate();
        }
    }

    [UIValue("audio-volume")]
    public float AudioVolume
    {
        get => Cfg.Audio.AudioVolume;
        set
        {
            Cfg.Audio.AudioVolume = Mathf.Clamp(value, 0f, 100f);
            MarkDirty();
        }
    }

    [UIValue("random-sound")]
    public bool EnableRandomSound
    {
        get => Cfg.Audio.RandomAudio;
        set
        {
            Cfg.Audio.RandomAudio = value;
            SaveImmediate();
        }
    }

    [UIAction("RespawnButtonClicked")]
    protected void OnRespawnButtonClicked()
    {
        FlushConfigIfDirty();
        _previewController.SpawnSplashPreview(this);
    }

    [UIAction("BackButtonPressed")]
    private void BackButtonPressed()
    {
        Plugin.AudioManager?.StopActiveAudio();
        AudioPreviewPlayer.Stop();
        FlushConfigIfDirty();
        _flowCoordinator?.DismissSelf();
    }

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
        _previewController.SchedulePreview(this, 0.5f);
    }

    protected override void DidDeactivate(bool removedFromHierarchy, bool screenSystemDisabling)
    {
        base.DidDeactivate(removedFromHierarchy, screenSystemDisabling);
        FlushConfigIfDirty();
        _previewController.StopSplashPreview();
    }

    protected override void OnDestroy()
    {
        FlushConfigIfDirty();
        _previewController.CleanupInstance();
        base.OnDestroy();
    }
}