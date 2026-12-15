using System.Collections;
using System.IO;
using FCSplash.Configuration;
using FCSplash.Installers;
using FCSplash.Managers;
using FCSplash.Managers.Images;
using FCSplash.Managers.Spawning;
using FCSplash.UI.Preview;
using FCSplash.Utils;
using FCSplash.Utils.Helpers;
using HarmonyLib;
using IPA;
using IPA.Utilities;
using SiraUtil.Zenject;
using UnityEngine;
using IPALogger = IPA.Logging.Logger;

namespace FCSplash;

[Plugin(RuntimeOptions.SingleStartInit)]
internal class Plugin
{
    internal static Plugin Instance { get; private set; } = null!;
    internal static IPALogger Log { get; private set; } = null!;
    internal static SplashAudioManager AudioManager { get; private set; } = null!;

    private Harmony? _harmony;
    private Coroutine? _preloadCoroutine;

    [Init]
    public void Init(IPALogger logger, Zenjector zenjector)
    {
        Instance = this;
        Log = logger;
        AudioManager = new SplashAudioManager();

        PluginConfig.Load();
        CreateRequiredFolders();

        zenjector.UseLogger(logger);
        zenjector.Install<GameInstaller>(Location.Player);
        zenjector.Install<MenuInstaller>(Location.Menu);
    }

    private static void CreateRequiredFolders()
    {
        string modFolder = Path.Combine(UnityGame.UserDataPath, "FCSplash");
        Directory.CreateDirectory(Path.Combine(modFolder, "Images & Gifs"));
        Directory.CreateDirectory(Path.Combine(modFolder, "Sounds"));
        Directory.CreateDirectory(Path.Combine(modFolder, "Assets"));
    }

    [OnEnable]
    public void OnEnable()
    {
        _harmony = new Harmony("com.fcsplash.mod");
        _harmony.PatchAll();

        BSMLHelper.ExtractAndEnsureCache("FcImageAudioViewController.bsml", overwriteExisting: false);
        _preloadCoroutine = SharedCoroutineStarter.Instance.StartCoroutine(PreloadStartupAssetsRoutine());
        Log.Info("FCSplash loaded");
    }

    private IEnumerator PreloadStartupAssetsRoutine()
    {
        try
        {
            yield return SplashImageCache.PreloadAssetsRoutine();
            yield return null;
            AudioManager.RefreshAvailableAudioFiles();
            yield return null;
            yield return SplashSpawner.WarmPoolRoutine();
        }
        finally
        {
            _preloadCoroutine = null;
        }
    }

    [OnDisable]
    public void OnDisable()
    {
        if (_preloadCoroutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_preloadCoroutine);
            _preloadCoroutine = null;
        }

        SplashPreviewController.Cleanup();
        AudioManager?.Cleanup();
        SplashSpawner.ClearCache();
        _harmony?.UnpatchSelf();
        _harmony = null;
    }
}