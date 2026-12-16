using System;
using System.IO;
using IPA.Utilities;
using Newtonsoft.Json;
using UnityEngine;

namespace FCSplash.Configuration;

public class PluginConfig
{
    public static PluginConfig Instance { get; set; } = new();

    [JsonProperty("General")]
    public GeneralSettings General { get; set; } = new();

    [JsonProperty("Text Settings")]
    public TextSettings Text { get; set; } = new();

    [JsonProperty("Particle Settings")]
    public ParticleSettings Particles { get; set; } = new();

    [JsonProperty("Animation Settings")]
    public AnimationSettings Animation { get; set; } = new();

    [JsonProperty("Audio Settings")]
    public AudioSettings Audio { get; set; } = new();

    public class GeneralSettings
    {
        public bool EnableMod { get; set; } = true;
        public bool ShowAtLastNoteWithoutFc { get; set; } = false;
        public bool DisableInReplays { get; set; } = true;
        public float GlobalScaleMultiplier { get; set; } = 0.8f;
        public float ZPositionDistance { get; set; } = 3.5f;
        public float LevelFinishDelay { get; set; } = 2.0f;
        public bool EnableRoundCorners { get; set; } = true;
        public bool EnableRandomImage { get; set; } = false;
        public string SelectedImage { get; set; } = string.Empty;
    }

    public class TextSettings
    {
        public bool EnableText { get; set; } = true;
        public bool Enable3DText { get; set; } = true;
        public string TextContent { get; set; } = "FULL COMBO";
        public int FontSize { get; set; } = 50;
        public bool EnableBold { get; set; } = true;
        public bool EnableItalic { get; set; } = true;
        public int TextColorR { get; set; } = 0;
        public int TextColorG { get; set; } = 255;
        public int TextColorB { get; set; } = 0;

        [JsonIgnore]
        public Color32 TextColor
        {
            get => new(ClampByte(TextColorR), ClampByte(TextColorG), ClampByte(TextColorB), 255);
            set
            {
                TextColorR = value.r;
                TextColorG = value.g;
                TextColorB = value.b;
            }
        }
    }

    public class ParticleSettings
    {
        public bool EnableFireworks { get; set; } = true;
        public int FireworkColorR { get; set; } = 255;
        public int FireworkColorG { get; set; } = 230;
        public int FireworkColorB { get; set; } = 100;

        [JsonIgnore]
        public Color32 FireworkColor
        {
            get => new(ClampByte(FireworkColorR), ClampByte(FireworkColorG), ClampByte(FireworkColorB), 255);
            set
            {
                FireworkColorR = value.r;
                FireworkColorG = value.g;
                FireworkColorB = value.b;
            }
        }
    }

    public class AnimationSettings
    {
        public float AnimationDuration { get; set; } = 1.0f;
        public string AnimationType { get; set; } = "Bounce";
        public bool EnableBounciness { get; set; } = true;
        public bool EnableHoverMotion { get; set; } = true;
        public bool EnableTiltMotion { get; set; } = true;
    }

    public class AudioSettings
    {
        public bool EnableAudio { get; set; } = true;
        public float AudioVolume { get; set; } = 100f;
        public bool RandomAudio { get; set; } = false;
        public string SelectedAudio { get; set; } = string.Empty;
    }

    private static readonly string ConfigPath = Path.Combine(UnityGame.UserDataPath, "FCSplash.json");

    private static byte ClampByte(int value) => (byte)Mathf.Clamp(value, 0, 255);

    public static void ClampValues(PluginConfig config)
    {
        config.General ??= new GeneralSettings();
        config.Text ??= new TextSettings();
        config.Particles ??= new ParticleSettings();
        config.Animation ??= new AnimationSettings();
        config.Audio ??= new AudioSettings();

        config.General.SelectedImage = SanitizeFileName(config.General.SelectedImage);
        config.Audio.SelectedAudio = SanitizeFileName(config.Audio.SelectedAudio);

        config.General.GlobalScaleMultiplier = Mathf.Clamp(config.General.GlobalScaleMultiplier, 0.1f, 5f);
        config.General.ZPositionDistance = Mathf.Clamp(config.General.ZPositionDistance, 0f, 10f);
        config.General.LevelFinishDelay = Mathf.Clamp(config.General.LevelFinishDelay, 0f, 15f);
        config.Text.FontSize = Mathf.Clamp(config.Text.FontSize, 10, 120);
        config.Animation.AnimationDuration = Mathf.Clamp(config.Animation.AnimationDuration, 0.1f, 10f);
        config.Audio.AudioVolume = Mathf.Clamp(config.Audio.AudioVolume, 0f, 100f);
    }

    public static void Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                string json = File.ReadAllText(ConfigPath);
                PluginConfig loaded = JsonConvert.DeserializeObject<PluginConfig>(json) ?? new PluginConfig();
                ClampValues(loaded);
                Instance = loaded;
            }
            else
            {
                Instance = new PluginConfig();
                ClampValues(Instance);
                Save();
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[Config] Failed to load config: {ex.Message}");
            Instance = new PluginConfig();
            ClampValues(Instance);
        }
    }

    private static string SanitizeFileName(string? value) =>
        string.IsNullOrEmpty(value) ? string.Empty : Path.GetFileName(value);

    public static void Save()
    {
        try
        {
            Instance ??= new PluginConfig();
            ClampValues(Instance);
            string json = JsonConvert.SerializeObject(Instance, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
        }
        catch (Exception ex)
        {
            Plugin.Log.Error($"[Config] Failed to save config: {ex.Message}");
        }
    }
}